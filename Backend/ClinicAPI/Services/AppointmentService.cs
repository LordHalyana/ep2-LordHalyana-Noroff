using Microsoft.EntityFrameworkCore;
using ClinicAPI.Data;
using ClinicAPI.Constants;
using ClinicAPI.DTOs.Appointments;
using ClinicAPI.Mapping;
using ClinicAPI.Services.Validation;

namespace ClinicAPI.Services;

/// <summary>
/// Service for handling appointment business logic
/// </summary>
public class AppointmentService : IAppointmentService
{
    private readonly ApplicationDbContext _context;
    private readonly IValidationService _validationService;

    public AppointmentService(ApplicationDbContext context, IValidationService validationService)
    {
        _context = context;
        _validationService = validationService;
    }

    /// <summary>
    /// Creates a new appointment with full validation and conflict checking
    /// </summary>
    public async Task<(bool success, AppointmentResponseDto? data, string? error)> CreateAppointmentAsync(CreateAppointmentDto dto)
    {
        if (dto.AppointmentDate <= DateTimeOffset.UtcNow)
            return (false, null, ErrorMessages.AppointmentInPast);

        var (isValid, error) = await _validationService.ValidateForeignKeysAsync(
            patientId: dto.PatientId,
            doctorId: dto.DoctorId,
            categoryId: dto.CategoryId,
            clinicId: dto.ClinicId);

        if (!isValid)
            return (false, null, error);

        // Use transaction to prevent race condition
        using var transaction = await _context.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
        try
        {
            // Check for conflicts inside transaction to prevent race conditions
            var (hasConflict, conflictError) = await CheckTimeConflictsAsync(
                dto.DoctorId, dto.PatientId, dto.AppointmentDate, dto.DurationMinutes);

            if (hasConflict)
            {
                await transaction.RollbackAsync();
                return (false, null, conflictError);
            }

            var appointment = dto.ToEntity();
            _context.Appointments.Add(appointment);
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            await _context.Entry(appointment).Reference(a => a.Patient).LoadAsync();
            await _context.Entry(appointment).Reference(a => a.Doctor).LoadAsync();
            await _context.Entry(appointment).Reference(a => a.Category).LoadAsync();
            await _context.Entry(appointment).Reference(a => a.Clinic).LoadAsync();

            return (true, appointment.ToResponseDto(), null);
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    /// <summary>
    /// Checks if the proposed appointment conflicts with existing appointments
    /// </summary>
    public async Task<(bool hasConflict, string? errorMessage)> CheckTimeConflictsAsync(
        int doctorId,
        int patientId,
        DateTimeOffset startTime,
        int durationMinutes,
        int? excludeAppointmentId = null)
    {
        var endTime = startTime.AddMinutes(durationMinutes);

        var doctorQuery = _context.Appointments.Where(a => a.DoctorId == doctorId);

        // If updating (not creating), exclude the current appointment from conflict check
        if (excludeAppointmentId.HasValue)
            doctorQuery = doctorQuery.Where(a => a.Id != excludeAppointmentId.Value);

        // In-memory conflict detection
        var doctorAppointments = await doctorQuery.ToListAsync();
        var hasDoctorClash = doctorAppointments.Any(a =>
            HasTimeOverlap(startTime, endTime, a.AppointmentDate, a.DurationMinutes)
        );

        if (hasDoctorClash)
            return (true, ErrorMessages.DoctorTimeSlotBooked);

        var patientQuery = _context.Appointments.Where(a => a.PatientId == patientId);

        if (excludeAppointmentId.HasValue)
            patientQuery = patientQuery.Where(a => a.Id != excludeAppointmentId.Value);

        var patientAppointments = await patientQuery.ToListAsync();
        var hasPatientClash = patientAppointments.Any(a =>
            HasTimeOverlap(startTime, endTime, a.AppointmentDate, a.DurationMinutes)
        );

        if (hasPatientClash)
            return (true, ErrorMessages.PatientDoubleBooked);

        return (false, null);
    }

    /// <summary>
    /// Determines if two time ranges overlap
    /// </summary>
    /// <param name="start1">First appointment start time</param>
    /// <param name="end1">First appointment end time</param>
    /// <param name="start2">Second appointment start time</param>
    /// <param name="duration2Minutes">Second appointment duration in minutes</param>
    /// <returns>True if the time ranges overlap</returns>
    private bool HasTimeOverlap(DateTimeOffset start1, DateTimeOffset end1, DateTimeOffset start2, int duration2Minutes)
    {
        var end2 = start2.AddMinutes(duration2Minutes);

        // Three overlap scenarios:
        // 1. New appointment starts during existing appointment
        // 2. New appointment ends during existing appointment
        // 3. New appointment completely encompasses existing appointment
        return (start1 >= start2 && start1 < end2) ||           // Scenario 1
               (end1 > start2 && end1 <= end2) ||               // Scenario 2
               (start1 <= start2 && end1 >= end2);              // Scenario 3
    }
}
