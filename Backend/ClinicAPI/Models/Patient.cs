using System.ComponentModel.DataAnnotations;
using ClinicAPI.Constants;

namespace ClinicAPI.Models;

public class Patient
{
    public int Id { get; set; }

    [Required(ErrorMessage = ErrorMessages.FirstNameRequired)]
    [StringLength(100, MinimumLength = 2, ErrorMessage = ErrorMessages.FirstNameLength)]
    public required string FirstName { get; set; }

    [Required(ErrorMessage = ErrorMessages.LastNameRequired)]
    [StringLength(100, MinimumLength = 2, ErrorMessage = ErrorMessages.LastNameLength)]
    public required string LastName { get; set; }

    [Required(ErrorMessage = ErrorMessages.DateOfBirthRequired)]
    [DataType(DataType.Date)]
    [PastDate(ErrorMessage = ErrorMessages.DateOfBirthInPast)]
    public required DateTime DateOfBirth { get; set; }

    [EmailAddress(ErrorMessage = ErrorMessages.InvalidEmailFormat)]
    [StringLength(200)]
    public string? Email { get; set; }

    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}

// Custom validator for dates that must be in the past
public class PastDateAttribute : ValidationAttribute
{
    public override bool IsValid(object? value)
    {
        if (value is DateTime date)
        {
            return date.Date < DateTime.Today;
        }
        // Null or non-DateTime values are invalid
        return false;
    }
}
