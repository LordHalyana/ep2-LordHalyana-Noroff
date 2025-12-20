using Microsoft.EntityFrameworkCore;
using ClinicAPI.Data;
using ClinicAPI.Constants;
using ClinicAPI.Models;

namespace ClinicAPI.Services.Validation;

/// <summary>
/// Service for common validation operations across the application
/// </summary>
public class ValidationService : IValidationService
{
    private readonly ApplicationDbContext _context;

    public ValidationService(ApplicationDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Validates that foreign key IDs exist in the database
    /// </summary>
    public async Task<(bool isValid, string? errorMessage)> ValidateForeignKeysAsync(
        int? patientId = null,
        int? doctorId = null,
        int? categoryId = null,
        int? clinicId = null,
        int? specialityId = null)
    {
        if (patientId.HasValue && !await _context.Patients.AnyAsync(p => p.Id == patientId))
            return (false, ErrorMessages.InvalidPatientId);

        if (doctorId.HasValue && !await _context.Doctors.AnyAsync(d => d.Id == doctorId))
            return (false, ErrorMessages.InvalidDoctorId);

        if (categoryId.HasValue && !await _context.Categories.AnyAsync(c => c.Id == categoryId))
            return (false, ErrorMessages.InvalidCategoryId);

        if (clinicId.HasValue && !await _context.Clinics.AnyAsync(c => c.Id == clinicId))
            return (false, ErrorMessages.InvalidClinicId);

        if (specialityId.HasValue && !await _context.Specialities.AnyAsync(s => s.Id == specialityId))
            return (false, ErrorMessages.InvalidSpecialityId);

        return (true, null);
    }

    /// <summary>
    /// Checks if a doctor's email already exists (excluding a specific doctor ID for updates)
    /// </summary>
    public async Task<bool> IsDoctorEmailDuplicateAsync(string email, int? excludeId = null)
    {
        if (excludeId.HasValue)
            return await _context.Doctors.AnyAsync(d => d.Email == email && d.Id != excludeId);

        return await _context.Doctors.AnyAsync(d => d.Email == email);
    }

    /// <summary>
    /// Checks if a patient's email already exists (excluding a specific patient ID for updates)
    /// </summary>
    public async Task<bool> IsPatientEmailDuplicateAsync(string? email, int? excludeId = null)
    {
        if (string.IsNullOrWhiteSpace(email))
            // Email is optional for patients, so null/empty is not a duplicate
            return false;

        if (excludeId.HasValue)
            return await _context.Patients.AnyAsync(p => p.Email == email && p.Id != excludeId);

        return await _context.Patients.AnyAsync(p => p.Email == email);
    }

    /// <summary>
    /// Checks if deleting an entity would violate referential integrity
    /// </summary>
    public async Task<(bool hasDependencies, string? errorMessage)> CheckDeletionDependenciesAsync(
        EntityType entityType, int id)
    {
        switch (entityType)
        {
            case EntityType.Category:
                if (await _context.Appointments.AnyAsync(a => a.CategoryId == id))
                    return (true, ErrorMessages.CannotDeleteCategoryWithAppointments);
                break;

            case EntityType.Clinic:
                if (await _context.Doctors.AnyAsync(d => d.ClinicId == id))
                    return (true, ErrorMessages.CannotDeleteClinicWithDependencies);
                if (await _context.Appointments.AnyAsync(a => a.ClinicId == id))
                    return (true, ErrorMessages.CannotDeleteClinicWithDependencies);
                break;

            case EntityType.Doctor:
                if (await _context.Appointments.AnyAsync(a => a.DoctorId == id))
                    return (true, ErrorMessages.CannotDeleteDoctorWithAppointments);
                break;

            case EntityType.Speciality:
                if (await _context.Doctors.AnyAsync(d => d.SpecialityId == id))
                    return (true, ErrorMessages.CannotDeleteSpecialityWithDoctors);
                break;

            default:
                throw new ArgumentException($"Unknown entity type: {entityType}", nameof(entityType));
        }

        return (false, null);
    }
}
