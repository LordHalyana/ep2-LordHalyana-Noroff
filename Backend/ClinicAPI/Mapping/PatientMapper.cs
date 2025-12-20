using ClinicAPI.DTOs.Patients;
using ClinicAPI.Models;

namespace ClinicAPI.Mapping;

public static class PatientMapper
{
    public static Patient ToEntity(this CreatePatientDto dto)
    {
        return new Patient
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            DateOfBirth = dto.DateOfBirth,
            Email = dto.Email
        };
    }

    public static void UpdateEntity(this UpdatePatientDto dto, Patient patient)
    {
        patient.FirstName = dto.FirstName;
        patient.LastName = dto.LastName;
        patient.DateOfBirth = dto.DateOfBirth;
        patient.Email = dto.Email;
    }

    public static PatientResponseDto ToResponseDto(this Patient patient)
    {
        return new PatientResponseDto
        {
            Id = patient.Id,
            FirstName = patient.FirstName,
            LastName = patient.LastName,
            DateOfBirth = patient.DateOfBirth,
            Email = patient.Email
        };
    }
}
