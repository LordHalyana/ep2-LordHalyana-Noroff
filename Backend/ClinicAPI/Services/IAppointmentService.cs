namespace ClinicAPI.Services;

/// <summary>
/// Service interface for appointment business logic
/// </summary>
public interface IAppointmentService
{
    /// <summary>
    /// Checks if the proposed appointment conflicts with existing appointments
    /// </summary>
    /// <param name="doctorId">The doctor's ID</param>
    /// <param name="patientId">The patient's ID</param>
    /// <param name="startTime">Appointment start time</param>
    /// <param name="durationMinutes">Appointment duration in minutes</param>
    /// <param name="excludeAppointmentId">Optional appointment ID to exclude (for updates)</param>
    /// <returns>Tuple indicating if conflict exists and error message if applicable</returns>
    Task<(bool hasConflict, string? errorMessage)> CheckTimeConflictsAsync(
        int doctorId,
        int patientId,
        DateTimeOffset startTime,
        int durationMinutes,
        int? excludeAppointmentId = null);

    /// <summary>
    /// Creates a new appointment with validation and conflict checking
    /// </summary>
    /// <param name="dto">Appointment creation data</param>
    /// <returns>Tuple with success status, created appointment data, and error message if failed</returns>
    Task<(bool success, DTOs.Appointments.AppointmentResponseDto? data, string? error)> CreateAppointmentAsync(
        DTOs.Appointments.CreateAppointmentDto dto);
}
