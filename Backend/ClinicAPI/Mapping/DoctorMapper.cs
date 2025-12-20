using ClinicAPI.DTOs.Doctors;
using ClinicAPI.Models;

namespace ClinicAPI.Mapping;

public static class DoctorMapper
{
    public static Doctor ToEntity(this CreateDoctorDto dto)
    {
        return new Doctor
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = dto.Email,
            PhoneNumber = dto.PhoneNumber,
            SpecialityId = dto.SpecialityId,
            ClinicId = dto.ClinicId
        };
    }

    public static void UpdateEntity(this UpdateDoctorDto dto, Doctor doctor)
    {
        doctor.FirstName = dto.FirstName;
        doctor.LastName = dto.LastName;
        doctor.Email = dto.Email;
        doctor.PhoneNumber = dto.PhoneNumber;
        doctor.SpecialityId = dto.SpecialityId;
        doctor.ClinicId = dto.ClinicId;
    }

    public static DoctorResponseDto ToResponseDto(this Doctor doctor)
    {
        return new DoctorResponseDto
        {
            Id = doctor.Id,
            FirstName = doctor.FirstName,
            LastName = doctor.LastName,
            Email = doctor.Email,
            PhoneNumber = doctor.PhoneNumber,
            SpecialityId = doctor.SpecialityId,
            // Navigation properties may be null if not included in query
            SpecialityName = doctor.Speciality?.Name ?? string.Empty,
            ClinicId = doctor.ClinicId,
            ClinicName = doctor.Clinic?.Name ?? string.Empty
        };
    }

    public static DoctorSearchResponseDto ToSearchResponseDto(this Doctor doctor)
    {
        return new DoctorSearchResponseDto
        {
            Id = doctor.Id,
            FullName = $"{doctor.FirstName} {doctor.LastName}",
            ClinicName = doctor.Clinic?.Name ?? string.Empty,
            SpecialityName = doctor.Speciality?.Name ?? string.Empty
        };
    }
}
