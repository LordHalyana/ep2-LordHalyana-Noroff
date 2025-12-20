namespace ClinicAPI.DTOs.Common;

/// <summary>
/// Standardized error response for all API endpoints
/// </summary>
public class ErrorResponseDto
{
    public string Message { get; set; } = string.Empty;
}
