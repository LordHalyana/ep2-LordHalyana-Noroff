using ClinicAPI.Models;
using ClinicAPI.DTOs.Clinics;

namespace ClinicAPI.Mapping;

public static class ClinicMapper
{
    public static ClinicResponseDto ToResponseDto(this Clinic clinic) =>
        new ClinicResponseDto
        {
            Id = clinic.Id,
            Name = clinic.Name,
            Address = clinic.Address,
            PhoneNumber = clinic.PhoneNumber
        };

    public static Clinic ToEntity(this CreateClinicDto dto) =>
        new Clinic
        {
            Name = dto.Name,
            Address = dto.Address,
            PhoneNumber = dto.PhoneNumber
        };

    public static void UpdateEntity(this CreateClinicDto dto, Clinic clinic)
    {
        clinic.Name = dto.Name;
        clinic.Address = dto.Address;
        clinic.PhoneNumber = dto.PhoneNumber;
    }
}
