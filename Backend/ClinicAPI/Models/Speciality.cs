using System.ComponentModel.DataAnnotations;
using ClinicAPI.Constants;

namespace ClinicAPI.Models;

public class Speciality
{
    public int Id { get; set; }

    [Required(ErrorMessage = ErrorMessages.SpecialityNameRequired)]
    [StringLength(100, MinimumLength = 2, ErrorMessage = ErrorMessages.SpecialityNameLength)]
    public required string Name { get; set; }

    public ICollection<Doctor> Doctors { get; set; } = new List<Doctor>();
}
