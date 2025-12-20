using System.ComponentModel.DataAnnotations;
using ClinicAPI.Constants;

namespace ClinicAPI.DTOs.Appointments;

public class UpdateAppointmentDto
{
    [Required(ErrorMessage = ErrorMessages.PatientIdRequired)]
    public int PatientId { get; set; }

    [Required(ErrorMessage = ErrorMessages.DoctorIdRequired)]
    public int DoctorId { get; set; }

    [Required(ErrorMessage = ErrorMessages.CategoryIdRequired)]
    public int CategoryId { get; set; }

    [Required(ErrorMessage = ErrorMessages.ClinicIdRequired)]
    public int ClinicId { get; set; }

    [Required(ErrorMessage = ErrorMessages.AppointmentDateRequired)]
    public DateTimeOffset AppointmentDate { get; set; }

    [Required(ErrorMessage = ErrorMessages.DurationRequired)]
    [Range(AppointmentConstants.MinDurationMinutes, AppointmentConstants.MaxDurationMinutes,
        ErrorMessage = ErrorMessages.DurationRange)]
    public int DurationMinutes { get; set; }
}
