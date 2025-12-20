using ClinicAPI.Models;
using ClinicAPI.DTOs.Categories;

namespace ClinicAPI.Mapping;

public static class CategoryMapper
{
    public static CategoryResponseDto ToResponseDto(this Category category) =>
        new CategoryResponseDto
        {
            Id = category.Id,
            Name = category.Name,
            Description = category.Description
        };

    public static Category ToEntity(this CreateCategoryDto dto) =>
        new Category
        {
            Name = dto.Name,
            Description = dto.Description
        };

    public static void UpdateEntity(this CreateCategoryDto dto, Category category)
    {
        category.Name = dto.Name;
        category.Description = dto.Description;
    }
}
