using System.ComponentModel.DataAnnotations;
using ClinicAPI.Constants;

namespace ClinicAPI.Models;

public class Clinic
{
    public int Id { get; set; }

    [Required(ErrorMessage = ErrorMessages.ClinicNameRequired)]
    [StringLength(200, MinimumLength = 2, ErrorMessage = ErrorMessages.ClinicNameLength)]
    public required string Name { get; set; }

    [Required(ErrorMessage = ErrorMessages.AddressRequired)]
    [StringLength(300, MinimumLength = 5, ErrorMessage = ErrorMessages.AddressLength)]
    public required string Address { get; set; }

    [Required(ErrorMessage = ErrorMessages.PhoneRequired)]
    [Phone(ErrorMessage = ErrorMessages.InvalidPhoneFormat)]
    [StringLength(20)]
    public required string PhoneNumber { get; set; }

    public ICollection<Doctor> Doctors { get; set; } = new List<Doctor>();
    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}
