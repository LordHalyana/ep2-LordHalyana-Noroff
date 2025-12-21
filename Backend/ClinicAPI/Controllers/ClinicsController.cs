using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ClinicAPI.Data;
using ClinicAPI.Models;
using ClinicAPI.Constants;
using ClinicAPI.DTOs.Common;
using ClinicAPI.DTOs.Clinics;
using ClinicAPI.Mapping;
using ClinicAPI.Services.Validation;

namespace ClinicAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ClinicsController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly IValidationService _validationService;

    public ClinicsController(ApplicationDbContext context, IValidationService validationService)
    {
        _context = context;
        _validationService = validationService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ClinicResponseDto>>> GetClinics()
    {
        var clinics = await _context.Clinics.AsNoTracking().ToListAsync();
        return Ok(clinics.Select(c => c.ToResponseDto()));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ClinicResponseDto>> GetClinic(int id)
    {
        var clinic = await _context.Clinics.FindAsync(id);

        if (clinic == null)
        {
            return NotFound(new ErrorResponseDto { Message = ErrorMessages.ClinicNotFound });
        }

        return clinic.ToResponseDto();
    }

    [HttpPost]
    public async Task<ActionResult<ClinicResponseDto>> PostClinic(CreateClinicDto dto)
    {
        var clinic = dto.ToEntity();
        _context.Clinics.Add(clinic);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetClinic), new { id = clinic.Id }, clinic.ToResponseDto());
    }

    [HttpPut("{id}")]
    [ProducesResponseType(typeof(ClinicResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> PutClinic(int id, CreateClinicDto dto)
    {
        var clinic = await _context.Clinics.FindAsync(id);
        if (clinic == null)
        {
            return NotFound(new ErrorResponseDto { Message = ErrorMessages.ClinicNotFound });
        }

        dto.UpdateEntity(clinic);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.Clinics.AnyAsync(e => e.Id == id))
            {
                return NotFound(new ErrorResponseDto { Message = ErrorMessages.ClinicNotFound });
            }
            throw;
        }

        return Ok(clinic.ToResponseDto());
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(typeof(SuccessResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> DeleteClinic(int id)
    {
        var clinic = await _context.Clinics.FindAsync(id);
        if (clinic == null)
        {
            return NotFound(new ErrorResponseDto { Message = ErrorMessages.ClinicNotFound });
        }

        var (hasDeps, depError) = await _validationService.CheckDeletionDependenciesAsync(EntityType.Clinic, id);
        if (hasDeps)
        {
            return BadRequest(new ErrorResponseDto { Message = depError ?? "Deletion conflict" });
        }

        _context.Clinics.Remove(clinic);
        await _context.SaveChangesAsync();

        return Ok(new SuccessResponseDto { Message = "Clinic deleted successfully" });
    }
}
