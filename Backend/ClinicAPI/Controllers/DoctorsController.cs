using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ClinicAPI.Data;
using ClinicAPI.Models;
using ClinicAPI.Constants;
using ClinicAPI.Services.Validation;
using ClinicAPI.DTOs.Doctors;
using ClinicAPI.DTOs.Common;
using ClinicAPI.Mapping;

namespace ClinicAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class DoctorsController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly IValidationService _validationService;

    public DoctorsController(ApplicationDbContext context, IValidationService validationService)
    {
        _context = context;
        _validationService = validationService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<DoctorResponseDto>>> GetDoctors()
    {
        var doctors = await _context.Doctors
            .AsNoTracking()
            .Include(d => d.Speciality)
            .Include(d => d.Clinic)
            .ToListAsync();

        return Ok(doctors.Select(d => d.ToResponseDto()));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<DoctorResponseDto>> GetDoctor(int id)
    {
        var doctor = await _context.Doctors
            .AsNoTracking()
            .Include(d => d.Speciality)
            .Include(d => d.Clinic)
            .FirstOrDefaultAsync(d => d.Id == id);

        if (doctor == null)
        {
            return NotFound(new ErrorResponseDto { Message = ErrorMessages.DoctorNotFound });
        }

        return doctor.ToResponseDto();
    }

    [HttpGet("search")]
    public async Task<ActionResult<IEnumerable<DoctorSearchResponseDto>>> SearchDoctors([FromQuery] string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return BadRequest(new ErrorResponseDto { Message = ErrorMessages.SearchNameRequired });
        }

        var doctors = await _context.Doctors
            .AsNoTracking()
            .Include(d => d.Speciality)
            .Include(d => d.Clinic)
            // Case-insensitive partial match on first or last name
            .Where(d => d.FirstName.Contains(name) || d.LastName.Contains(name))
            .ToListAsync();

        if (!doctors.Any())
        {
            return NotFound(new ErrorResponseDto { Message = ErrorMessages.NoDoctorsFound });
        }

        return Ok(doctors.Select(d => d.ToSearchResponseDto()).ToList());
    }

    [HttpPost]
    public async Task<ActionResult<DoctorResponseDto>> PostDoctor(CreateDoctorDto dto)
    {
        var (isValid, error) = await _validationService.ValidateForeignKeysAsync(
            specialityId: dto.SpecialityId,
            clinicId: dto.ClinicId);

        if (!isValid)
            return BadRequest(new ErrorResponseDto { Message = error ?? "Validation failed" });

        if (await _validationService.IsDoctorEmailDuplicateAsync(dto.Email))
        {
            return BadRequest(new ErrorResponseDto { Message = ErrorMessages.DuplicateDoctorEmail });
        }

        var doctor = dto.ToEntity();
        _context.Doctors.Add(doctor);
        await _context.SaveChangesAsync();

        await _context.Entry(doctor).Reference(d => d.Speciality).LoadAsync();
        await _context.Entry(doctor).Reference(d => d.Clinic).LoadAsync();

        return CreatedAtAction(nameof(GetDoctor), new { id = doctor.Id }, doctor.ToResponseDto());
    }

    [HttpPut("{id}")]
    [ProducesResponseType(typeof(DoctorResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> PutDoctor(int id, UpdateDoctorDto dto)
    {
        var doctor = await _context.Doctors.FindAsync(id);
        if (doctor == null)
        {
            return NotFound(new ErrorResponseDto { Message = ErrorMessages.DoctorNotFound });
        }

        var (isValid, error) = await _validationService.ValidateForeignKeysAsync(
            specialityId: dto.SpecialityId,
            clinicId: dto.ClinicId);

        if (!isValid)
            return BadRequest(new ErrorResponseDto { Message = error ?? "Validation failed" });

        if (await _validationService.IsDoctorEmailDuplicateAsync(dto.Email, id))
        {
            return BadRequest(new ErrorResponseDto { Message = ErrorMessages.DuplicateDoctorEmail });
        }

        dto.UpdateEntity(doctor);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.Doctors.AnyAsync(e => e.Id == id))
            {
                return NotFound(new ErrorResponseDto { Message = ErrorMessages.DoctorNotFound });
            }
            throw;
        }

        // Reload with navigation properties for response
        var updatedDoctor = await _context.Doctors
            .AsNoTracking()
            .Include(d => d.Speciality)
            .Include(d => d.Clinic)
            .FirstAsync(d => d.Id == id);

        return Ok(updatedDoctor.ToResponseDto());
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(typeof(SuccessResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> DeleteDoctor(int id)
    {
        var doctor = await _context.Doctors.FindAsync(id);
        if (doctor == null)
        {
            return NotFound(new ErrorResponseDto { Message = ErrorMessages.DoctorNotFound });
        }

        var (hasDeps, depError) = await _validationService.CheckDeletionDependenciesAsync(EntityType.Doctor, id);
        if (hasDeps)
        {
            return BadRequest(new ErrorResponseDto { Message = depError ?? "Cannot delete doctor" });
        }

        _context.Doctors.Remove(doctor);
        await _context.SaveChangesAsync();

        return Ok(new SuccessResponseDto { Message = "Doctor deleted successfully" });
    }
}
