using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ClinicAPI.Data;
using ClinicAPI.Models;
using ClinicAPI.Constants;
using ClinicAPI.Services.Validation;
using ClinicAPI.DTOs.Patients;
using ClinicAPI.DTOs.Common;
using ClinicAPI.Mapping;

namespace ClinicAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PatientsController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly IValidationService _validationService;

    public PatientsController(ApplicationDbContext context, IValidationService validationService)
    {
        _context = context;
        _validationService = validationService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<PatientResponseDto>>> GetPatients()
    {
        var patients = await _context.Patients.AsNoTracking().ToListAsync();
        return Ok(patients.Select(p => p.ToResponseDto()));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<PatientResponseDto>> GetPatient(int id)
    {
        var patient = await _context.Patients.FindAsync(id);

        if (patient == null)
        {
            return NotFound(new ErrorResponseDto { Message = ErrorMessages.PatientNotFound });
        }

        return patient.ToResponseDto();
    }

    [HttpGet("lookup")]
    public async Task<ActionResult<PatientResponseDto>> LookupPatient(
        [FromQuery] string firstName,
        [FromQuery] string lastName,
        [FromQuery] string dateOfBirth)
    {
        if (string.IsNullOrWhiteSpace(firstName) ||
            string.IsNullOrWhiteSpace(lastName) ||
            string.IsNullOrWhiteSpace(dateOfBirth))
        {
            return BadRequest(new ErrorResponseDto { Message = ErrorMessages.RequiredPatientLookupFields });
        }

        if (!DateTime.TryParse(dateOfBirth, out DateTime dob))
        {
            return BadRequest(new ErrorResponseDto { Message = ErrorMessages.InvalidDateOfBirthFormat });
        }

        var patient = await _context.Patients
            .AsNoTracking()
            // Exact match required on all three fields to uniquely identify patient
            .FirstOrDefaultAsync(p =>
                p.FirstName.ToLower() == firstName.ToLower() &&
                p.LastName.ToLower() == lastName.ToLower() &&
                p.DateOfBirth.Date == dob.Date
            );

        if (patient == null)
        {
            return NotFound(new ErrorResponseDto { Message = ErrorMessages.PatientNotFound });
        }

        return patient.ToResponseDto();
    }

    [HttpPost]
    public async Task<ActionResult<PatientResponseDto>> PostPatient(CreatePatientDto dto)
    {
        if (await _validationService.IsPatientEmailDuplicateAsync(dto.Email))
        {
            return BadRequest(new ErrorResponseDto { Message = ErrorMessages.DuplicatePatientEmail });
        }

        var patient = dto.ToEntity();
        _context.Patients.Add(patient);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetPatient), new { id = patient.Id }, patient.ToResponseDto());
    }

    [HttpPut("{id}")]
    [ProducesResponseType(typeof(PatientResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> PutPatient(int id, UpdatePatientDto dto)
    {
        var patient = await _context.Patients.FindAsync(id);
        if (patient == null)
        {
            return NotFound(new ErrorResponseDto { Message = ErrorMessages.PatientNotFound });
        }

        if (await _validationService.IsPatientEmailDuplicateAsync(dto.Email, id))
        {
            return BadRequest(new ErrorResponseDto { Message = ErrorMessages.DuplicatePatientEmail });
        }

        dto.UpdateEntity(patient);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.Patients.AnyAsync(e => e.Id == id))
            {
                return NotFound(new ErrorResponseDto { Message = ErrorMessages.PatientNotFound });
            }
            throw;
        }

        return Ok(patient.ToResponseDto());
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(typeof(SuccessResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> DeletePatient(int id)
    {
        var patient = await _context.Patients.FindAsync(id);
        if (patient == null)
        {
            return NotFound(new ErrorResponseDto { Message = ErrorMessages.PatientNotFound });
        }

        if (await _context.Appointments.AnyAsync(a => a.PatientId == id))
        {
            return BadRequest(new ErrorResponseDto { Message = "Cannot delete patient with existing appointments" });
        }

        _context.Patients.Remove(patient);
        await _context.SaveChangesAsync();

        return Ok(new SuccessResponseDto { Message = "Patient deleted successfully" });
    }
}
