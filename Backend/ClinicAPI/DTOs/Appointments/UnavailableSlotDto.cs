namespace ClinicAPI.DTOs.Appointments;

public class UnavailableSlotDto
{
    public DateTimeOffset StartTime { get; set; }
    public DateTimeOffset EndTime { get; set; }
    public int DurationMinutes { get; set; }
}
