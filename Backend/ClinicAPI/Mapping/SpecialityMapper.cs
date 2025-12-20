using ClinicAPI.Models;
using ClinicAPI.DTOs.Specialities;

namespace ClinicAPI.Mapping;

public static class SpecialityMapper
{
    public static SpecialityResponseDto ToResponseDto(this Speciality speciality) =>
        new SpecialityResponseDto
        {
            Id = speciality.Id,
            Name = speciality.Name
        };

    public static Speciality ToEntity(this CreateSpecialityDto dto) =>
        new Speciality
        {
            Name = dto.Name
        };

    public static void UpdateEntity(this CreateSpecialityDto dto, Speciality speciality)
    {
        speciality.Name = dto.Name;
    }
}
