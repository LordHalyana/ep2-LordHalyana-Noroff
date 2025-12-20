using System.ComponentModel.DataAnnotations;
using ClinicAPI.Constants;

namespace ClinicAPI.DTOs.Specialities;

public class CreateSpecialityDto
{
    [Required(ErrorMessage = ErrorMessages.SpecialityNameRequired)]
    [StringLength(100, MinimumLength = 2, ErrorMessage = ErrorMessages.SpecialityNameLength)]
    public required string Name { get; set; }
}
