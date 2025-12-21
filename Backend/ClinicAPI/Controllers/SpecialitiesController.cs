using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ClinicAPI.Data;
using ClinicAPI.Models;
using ClinicAPI.Constants;
using ClinicAPI.DTOs.Common;
using ClinicAPI.DTOs.Specialities;
using ClinicAPI.Mapping;
using ClinicAPI.Services.Validation;

namespace ClinicAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class SpecialitiesController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly IValidationService _validationService;

    public SpecialitiesController(ApplicationDbContext context, IValidationService validationService)
    {
        _context = context;
        _validationService = validationService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<SpecialityResponseDto>>> GetSpecialities()
    {
        var specialities = await _context.Specialities.AsNoTracking().ToListAsync();
        return Ok(specialities.Select(s => s.ToResponseDto()));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<SpecialityResponseDto>> GetSpeciality(int id)
    {
        var speciality = await _context.Specialities.FindAsync(id);

        if (speciality == null)
        {
            return NotFound(new ErrorResponseDto { Message = ErrorMessages.SpecialityNotFound });
        }

        return speciality.ToResponseDto();
    }

    [HttpPost]
    public async Task<ActionResult<SpecialityResponseDto>> PostSpeciality(CreateSpecialityDto dto)
    {
        if (await _context.Specialities.AnyAsync(s => s.Name == dto.Name))
        {
            return BadRequest(new ErrorResponseDto { Message = ErrorMessages.DuplicateSpecialityName });
        }

        var speciality = dto.ToEntity();
        _context.Specialities.Add(speciality);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetSpeciality), new { id = speciality.Id }, speciality.ToResponseDto());
    }

    [HttpPut("{id}")]
    [ProducesResponseType(typeof(SpecialityResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> PutSpeciality(int id, CreateSpecialityDto dto)
    {
        var speciality = await _context.Specialities.FindAsync(id);
        if (speciality == null)
        {
            return NotFound(new ErrorResponseDto { Message = ErrorMessages.SpecialityNotFound });
        }

        if (await _context.Specialities.AnyAsync(s => s.Name == dto.Name && s.Id != id))
        {
            return BadRequest(new ErrorResponseDto { Message = ErrorMessages.DuplicateSpecialityName });
        }

        dto.UpdateEntity(speciality);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.Specialities.AnyAsync(e => e.Id == id))
            {
                return NotFound(new ErrorResponseDto { Message = ErrorMessages.SpecialityNotFound });
            }
            throw;
        }

        return Ok(speciality.ToResponseDto());
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(typeof(SuccessResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> DeleteSpeciality(int id)
    {
        var speciality = await _context.Specialities.FindAsync(id);
        if (speciality == null)
        {
            return NotFound(new ErrorResponseDto { Message = ErrorMessages.SpecialityNotFound });
        }

        var (hasDeps, depError) = await _validationService.CheckDeletionDependenciesAsync(EntityType.Speciality, id);
        if (hasDeps)
        {
            return BadRequest(new ErrorResponseDto { Message = depError ?? "Cannot delete speciality" });
        }

        _context.Specialities.Remove(speciality);
        await _context.SaveChangesAsync();

        return Ok(new SuccessResponseDto { Message = "Speciality deleted successfully" });
    }
}
