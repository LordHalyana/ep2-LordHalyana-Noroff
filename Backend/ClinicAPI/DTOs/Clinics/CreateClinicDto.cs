using System.ComponentModel.DataAnnotations;
using ClinicAPI.Constants;

namespace ClinicAPI.DTOs.Clinics;

public class CreateClinicDto
{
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
}
