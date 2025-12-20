using System.ComponentModel.DataAnnotations;
using ClinicAPI.Constants;

namespace ClinicAPI.DTOs.Patients;

public class UpdatePatientDto
{
    [Required(ErrorMessage = ErrorMessages.FirstNameRequired)]
    [StringLength(100, MinimumLength = 2, ErrorMessage = ErrorMessages.FirstNameLength)]
    public required string FirstName { get; set; }

    [Required(ErrorMessage = ErrorMessages.LastNameRequired)]
    [StringLength(100, MinimumLength = 2, ErrorMessage = ErrorMessages.LastNameLength)]
    public required string LastName { get; set; }

    [Required(ErrorMessage = ErrorMessages.DateOfBirthRequired)]
    [DataType(DataType.Date)]
    public required DateTime DateOfBirth { get; set; }

    [EmailAddress(ErrorMessage = ErrorMessages.InvalidEmailFormat)]
    [StringLength(200)]
    public string? Email { get; set; }
}
