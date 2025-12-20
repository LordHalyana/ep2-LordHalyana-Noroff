namespace ClinicAPI.DTOs.Doctors;

public class DoctorSearchResponseDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string ClinicName { get; set; } = string.Empty;
    public string SpecialityName { get; set; } = string.Empty;
}
