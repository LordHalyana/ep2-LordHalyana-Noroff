using System.ComponentModel.DataAnnotations;
using ClinicAPI.Constants;

namespace ClinicAPI.Models;

public class Doctor
{
    public int Id { get; set; }

    [Required(ErrorMessage = ErrorMessages.FirstNameRequired)]
    [StringLength(100, MinimumLength = 2, ErrorMessage = ErrorMessages.FirstNameLength)]
    public required string FirstName { get; set; }

    [Required(ErrorMessage = ErrorMessages.LastNameRequired)]
    [StringLength(100, MinimumLength = 2, ErrorMessage = ErrorMessages.LastNameLength)]
    public required string LastName { get; set; }

    [Required(ErrorMessage = ErrorMessages.EmailRequired)]
    [EmailAddress(ErrorMessage = ErrorMessages.InvalidEmailFormat)]
    [StringLength(200)]
    public required string Email { get; set; }

    [Required(ErrorMessage = ErrorMessages.PhoneRequired)]
    [Phone(ErrorMessage = ErrorMessages.InvalidPhoneFormat)]
    [StringLength(20)]
    public required string PhoneNumber { get; set; }

    public int SpecialityId { get; set; }
    public int ClinicId { get; set; }

    public Speciality Speciality { get; set; } = null!;
    public Clinic Clinic { get; set; } = null!;
    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}
