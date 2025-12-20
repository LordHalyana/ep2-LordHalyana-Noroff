using ClinicAPI.DTOs.Appointments;
using ClinicAPI.Models;

namespace ClinicAPI.Mapping;

public static class AppointmentMapper
{
    public static Appointment ToEntity(this CreateAppointmentDto dto)
    {
        return new Appointment
        {
            PatientId = dto.PatientId,
            DoctorId = dto.DoctorId,
            CategoryId = dto.CategoryId,
            ClinicId = dto.ClinicId,
            AppointmentDate = dto.AppointmentDate,
            DurationMinutes = dto.DurationMinutes,
            // Audit timestamp set at creation time only
            CreatedAt = DateTimeOffset.UtcNow
        };
    }

    public static void UpdateEntity(this UpdateAppointmentDto dto, Appointment entity)
    {
        // CreatedAt is intentionally not updated - it's an immutable audit field
        entity.PatientId = dto.PatientId;
        entity.DoctorId = dto.DoctorId;
        entity.CategoryId = dto.CategoryId;
        entity.ClinicId = dto.ClinicId;
        entity.AppointmentDate = dto.AppointmentDate;
        entity.DurationMinutes = dto.DurationMinutes;
    }

    public static AppointmentResponseDto ToResponseDto(this Appointment appointment)
    {
        return new AppointmentResponseDto
        {
            Id = appointment.Id,
            AppointmentDate = appointment.AppointmentDate,
            DurationMinutes = appointment.DurationMinutes,
            CreatedAt = appointment.CreatedAt,
            Patient = new AppointmentResponseDto.PatientInfo
            {
                Id = appointment.Patient.Id,
                FirstName = appointment.Patient.FirstName,
                LastName = appointment.Patient.LastName,
                Email = appointment.Patient.Email,
                DateOfBirth = appointment.Patient.DateOfBirth
            },
            Doctor = new AppointmentResponseDto.DoctorInfo
            {
                Id = appointment.Doctor.Id,
                FirstName = appointment.Doctor.FirstName,
                LastName = appointment.Doctor.LastName
            },
            Category = new AppointmentResponseDto.CategoryInfo
            {
                Id = appointment.Category.Id,
                Name = appointment.Category.Name
            },
            Clinic = new AppointmentResponseDto.ClinicInfo
            {
                Id = appointment.Clinic.Id,
                Name = appointment.Clinic.Name
            }
        };
    }
}
