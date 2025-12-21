using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ClinicAPI.Data;
using ClinicAPI.Models;
using ClinicAPI.Constants;
using ClinicAPI.Services;
using ClinicAPI.Services.Validation;
using ClinicAPI.DTOs.Appointments;
using ClinicAPI.DTOs.Common;
using ClinicAPI.Mapping;

namespace ClinicAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AppointmentsController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly IAppointmentService _appointmentService;
    private readonly IValidationService _validationService;

    public AppointmentsController(ApplicationDbContext context, IAppointmentService appointmentService, IValidationService validationService)
    {
        _context = context;
        _appointmentService = appointmentService;
        _validationService = validationService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<AppointmentResponseDto>>> GetAppointments()
    {
        var appointments = await _context.Appointments
            .AsNoTracking()
            .Include(a => a.Patient)
            .Include(a => a.Doctor)
            .Include(a => a.Category)
            .Include(a => a.Clinic)
            .ToListAsync();

        return appointments.Select(a => a.ToResponseDto()).ToList();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<AppointmentResponseDto>> GetAppointment(int id)
    {
        var appointment = await _context.Appointments
            .AsNoTracking()
            .Include(a => a.Patient)
            .Include(a => a.Doctor)
            .Include(a => a.Category)
            .Include(a => a.Clinic)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (appointment == null)
        {
            return NotFound(new ErrorResponseDto { Message = ErrorMessages.AppointmentNotFound });
        }

        return appointment.ToResponseDto();
    }

    // POST: api/Appointments
    [HttpPost]
    public async Task<ActionResult<AppointmentResponseDto>> PostAppointment(CreateAppointmentDto dto)
    {
        var (success, data, error) = await _appointmentService.CreateAppointmentAsync(dto);

        if (!success)
            return BadRequest(new ErrorResponseDto { Message = error ?? "Unknown error" });

        return CreatedAtAction(nameof(GetAppointment), new { id = data!.Id }, data);
    }

    [HttpPut("{id}")]
    [ProducesResponseType(typeof(AppointmentResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> PutAppointment(int id, UpdateAppointmentDto dto)
    {
        var appointment = await _context.Appointments.FindAsync(id);
        if (appointment == null)
        {
            return NotFound(new ErrorResponseDto { Message = ErrorMessages.AppointmentNotFound });
        }

        if (dto.AppointmentDate <= DateTimeOffset.UtcNow)
        {
            return BadRequest(new ErrorResponseDto { Message = ErrorMessages.AppointmentInPast });
        }

        var (isValid, error) = await _validationService.ValidateForeignKeysAsync(
            patientId: dto.PatientId,
            doctorId: dto.DoctorId,
            categoryId: dto.CategoryId,
            clinicId: dto.ClinicId);

        if (!isValid)
            return BadRequest(new ErrorResponseDto { Message = error ?? "Validation failed" });

        // Use transaction to prevent race condition during update
        using var transaction = await _context.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
        try
        {
            // Exclude self from conflict check
            var (hasConflict, errorMessage) = await _appointmentService.CheckTimeConflictsAsync(
                dto.DoctorId, dto.PatientId,
                dto.AppointmentDate, dto.DurationMinutes,
                excludeAppointmentId: id);

            if (hasConflict)
            {
                await transaction.RollbackAsync();
                return BadRequest(new ErrorResponseDto { Message = errorMessage ?? "Time conflict" });
            }

            dto.UpdateEntity(appointment);
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            await transaction.RollbackAsync();
            if (!await _context.Appointments.AnyAsync(e => e.Id == id))
            {
                return NotFound(new ErrorResponseDto { Message = ErrorMessages.AppointmentNotFound });
            }
            throw;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }

        var updatedAppointment = await _context.Appointments
            .AsNoTracking()
            .Include(a => a.Patient)
            .Include(a => a.Doctor)
            .Include(a => a.Category)
            .Include(a => a.Clinic)
            .FirstAsync(a => a.Id == id);

        return Ok(updatedAppointment.ToResponseDto());
    }

    // GET: api/Appointments/unavailable-slots?doctorId=1&date=2025-11-30
    [HttpGet("unavailable-slots")]
    public async Task<ActionResult<IEnumerable<UnavailableSlotDto>>> GetUnavailableSlots([FromQuery] int doctorId, [FromQuery] string date)
    {
        if (doctorId <= 0)
        {
            return BadRequest(new ErrorResponseDto { Message = ErrorMessages.ValidDoctorIdRequired });
        }

        if (string.IsNullOrWhiteSpace(date))
        {
            return BadRequest(new ErrorResponseDto { Message = ErrorMessages.DateRequired });
        }

        if (!DateTime.TryParse(date, out DateTime targetDate))
        {
            return BadRequest(new ErrorResponseDto { Message = ErrorMessages.InvalidDateFormat });
        }

        // Create a 24-hour range from midnight to midnight (exclusive end)
        var startOfDay = targetDate.Date;
        var endOfDay = startOfDay.AddDays(1);

        var appointments = await _context.Appointments
            .Where(a => a.DoctorId == doctorId &&
                       a.AppointmentDate >= startOfDay &&
                       a.AppointmentDate < endOfDay)
            .Select(a => new UnavailableSlotDto
            {
                StartTime = a.AppointmentDate,
                EndTime = a.AppointmentDate.AddMinutes(a.DurationMinutes),
                DurationMinutes = a.DurationMinutes
            })
            .ToListAsync();

        return Ok(appointments);
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(typeof(SuccessResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteAppointment(int id)
    {
        var appointment = await _context.Appointments.FindAsync(id);
        if (appointment == null)
        {
            return NotFound(new ErrorResponseDto { Message = ErrorMessages.AppointmentNotFound });
        }

        _context.Appointments.Remove(appointment);
        await _context.SaveChangesAsync();

        return Ok(new SuccessResponseDto { Message = "Appointment deleted successfully" });
    }
}
