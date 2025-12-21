using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ClinicAPI.Data;
using ClinicAPI.Models;
using ClinicAPI.Constants;
using ClinicAPI.DTOs.Common;
using ClinicAPI.DTOs.Categories;
using ClinicAPI.Mapping;
using ClinicAPI.Services.Validation;

namespace ClinicAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CategoriesController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly IValidationService _validationService;

    public CategoriesController(ApplicationDbContext context, IValidationService validationService)
    {
        _context = context;
        _validationService = validationService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CategoryResponseDto>>> GetCategories()
    {
        var categories = await _context.Categories.AsNoTracking().ToListAsync();
        return Ok(categories.Select(c => c.ToResponseDto()));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<CategoryResponseDto>> GetCategory(int id)
    {
        var category = await _context.Categories.FindAsync(id);

        if (category == null)
        {
            return NotFound(new ErrorResponseDto { Message = ErrorMessages.CategoryNotFound });
        }

        return category.ToResponseDto();
    }

    [HttpPost]
    public async Task<ActionResult<CategoryResponseDto>> PostCategory(CreateCategoryDto dto)
    {
        var category = dto.ToEntity();
        _context.Categories.Add(category);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetCategory), new { id = category.Id }, category.ToResponseDto());
    }

    [HttpPut("{id}")]
    [ProducesResponseType(typeof(CategoryResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> PutCategory(int id, CreateCategoryDto dto)
    {
        var category = await _context.Categories.FindAsync(id);
        if (category == null)
        {
            return NotFound(new ErrorResponseDto { Message = ErrorMessages.CategoryNotFound });
        }

        dto.UpdateEntity(category);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.Categories.AnyAsync(e => e.Id == id))
            {
                return NotFound(new ErrorResponseDto { Message = ErrorMessages.CategoryNotFound });
            }
            throw;
        }

        return Ok(category.ToResponseDto());
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(typeof(SuccessResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> DeleteCategory(int id)
    {
        var category = await _context.Categories.FindAsync(id);
        if (category == null)
        {
            return NotFound(new ErrorResponseDto { Message = ErrorMessages.CategoryNotFound });
        }

        var (hasDeps, depError) = await _validationService.CheckDeletionDependenciesAsync(EntityType.Category, id);
        if (hasDeps)
        {
            return BadRequest(new ErrorResponseDto { Message = depError ?? "Deletion conflict" });
        }

        _context.Categories.Remove(category);
        await _context.SaveChangesAsync();

        return Ok(new SuccessResponseDto { Message = "Category deleted successfully" });
    }
}
