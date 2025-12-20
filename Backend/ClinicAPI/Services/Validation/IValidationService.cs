namespace ClinicAPI.Services.Validation;

using ClinicAPI.Models;

/// <summary>
/// Service for common validation operations across the application
/// </summary>
public interface IValidationService
{
    /// <summary>
    /// Validates that foreign key IDs exist in the database
    /// </summary>
    /// <returns>Tuple with validation result and error message if invalid</returns>
    Task<(bool isValid, string? errorMessage)> ValidateForeignKeysAsync(
        int? patientId = null,
        int? doctorId = null,
        int? categoryId = null,
        int? clinicId = null,
        int? specialityId = null);

    /// <summary>
    /// Checks if a doctor's email already exists (excluding a specific doctor ID for updates)
    /// </summary>
    Task<bool> IsDoctorEmailDuplicateAsync(string email, int? excludeId = null);

    /// <summary>
    /// Checks if a patient's email already exists (excluding a specific patient ID for updates)
    /// </summary>
    Task<bool> IsPatientEmailDuplicateAsync(string? email, int? excludeId = null);

    /// <summary>
    /// Checks if deleting an entity would violate referential integrity
    /// </summary>
    Task<(bool hasDependencies, string? errorMessage)> CheckDeletionDependenciesAsync(
        EntityType entityType, int id);
}
