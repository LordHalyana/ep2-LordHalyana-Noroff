using System.ComponentModel.DataAnnotations;
using ClinicAPI.Constants;

namespace ClinicAPI.Models;

public class Appointment
{
    public int Id { get; set; }

    [Required(ErrorMessage = ErrorMessages.AppointmentDateRequired)]
    public required DateTimeOffset AppointmentDate { get; set; }

    [Required(ErrorMessage = ErrorMessages.DurationRequired)]
    [Range(AppointmentConstants.MinDurationMinutes, AppointmentConstants.MaxDurationMinutes,
           ErrorMessage = ErrorMessages.DurationRange)]
    public required int DurationMinutes { get; set; }

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    // Foreign keys
    public int PatientId { get; set; }
    public int DoctorId { get; set; }
    public int CategoryId { get; set; }
    public int ClinicId { get; set; }

    public Patient Patient { get; set; } = null!;
    public Doctor Doctor { get; set; } = null!;
    public Category Category { get; set; } = null!;
    public Clinic Clinic { get; set; } = null!;
}
