namespace ClinicAPI.DTOs.Appointments;

public class AppointmentResponseDto
{
    public int Id { get; set; }
    public DateTimeOffset AppointmentDate { get; set; }
    public int DurationMinutes { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public PatientInfo Patient { get; set; } = null!;
    public DoctorInfo Doctor { get; set; } = null!;
    public CategoryInfo Category { get; set; } = null!;
    public ClinicInfo Clinic { get; set; } = null!;

    public class PatientInfo
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string? Email { get; set; }
        public DateTime DateOfBirth { get; set; }
    }

    public class DoctorInfo
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
    }

    public class CategoryInfo
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }

    public class ClinicInfo
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}
