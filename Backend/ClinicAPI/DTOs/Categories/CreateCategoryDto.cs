using System.ComponentModel.DataAnnotations;
using ClinicAPI.Constants;

namespace ClinicAPI.DTOs.Categories;

public class CreateCategoryDto
{
    [Required(ErrorMessage = ErrorMessages.CategoryNameRequired)]
    [StringLength(100, MinimumLength = 2, ErrorMessage = ErrorMessages.CategoryNameLength)]
    public required string Name { get; set; }

    [StringLength(500, ErrorMessage = ErrorMessages.CategoryDescriptionLength)]
    public string? Description { get; set; }
}
