using ClinicAPI.Data;
using ClinicAPI.Models;
using ClinicAPI.Services.Validation;
using Microsoft.EntityFrameworkCore;

namespace ClinicAPI.Tests;

public class ValidationServiceTests
{
    private ApplicationDbContext CreateInMemoryContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new ApplicationDbContext(options);
    }

    [Fact]
    public async Task IsDoctorEmailDuplicate_WhenEmailExists_ReturnsTrue()
    {
        // Arrange
        using var context = CreateInMemoryContext();
        var service = new ValidationService(context);

        var speciality = new Speciality { Name = "Cardiology" };
        var clinic = new Clinic { Name = "Test Clinic", Address = "123 St", PhoneNumber = "+47 123" };
        context.Specialities.Add(speciality);
        context.Clinics.Add(clinic);
        await context.SaveChangesAsync();

        context.Doctors.Add(new Doctor
        {
            FirstName = "Jane",
            LastName = "Smith",
            Email = "jane.smith@clinic.com",
            PhoneNumber = "+47 123 45 678",
            SpecialityId = speciality.Id,
            ClinicId = clinic.Id
        });
        await context.SaveChangesAsync();

        // Act
        var result = await service.IsDoctorEmailDuplicateAsync("jane.smith@clinic.com");

        // Assert
        Assert.True(result);
    }

    [Fact]
    public async Task IsDoctorEmailDuplicate_WhenEmailDoesNotExist_ReturnsFalse()
    {
        // Arrange
        using var context = CreateInMemoryContext();
        var service = new ValidationService(context);

        // Act
        var result = await service.IsDoctorEmailDuplicateAsync("nonexistent@clinic.com");

        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task IsPatientEmailDuplicate_WhenEmailExists_ReturnsTrue()
    {
        // Arrange
        using var context = CreateInMemoryContext();
        var service = new ValidationService(context);

        context.Patients.Add(new Patient
        {
            FirstName = "John",
            LastName = "Doe",
            DateOfBirth = new DateTime(1990, 1, 1),
            Email = "john.doe@example.com"
        });
        await context.SaveChangesAsync();

        // Act
        var result = await service.IsPatientEmailDuplicateAsync("john.doe@example.com");

        // Assert
        Assert.True(result);
    }

    [Fact]
    public async Task IsPatientEmailDuplicate_WhenEmailDoesNotExist_ReturnsFalse()
    {
        // Arrange
        using var context = CreateInMemoryContext();
        var service = new ValidationService(context);

        // Act
        var result = await service.IsPatientEmailDuplicateAsync("nonexistent@example.com");

        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task CheckDeletionDependencies_Doctor_WhenAppointmentsExist_ReturnsTrue()
    {
        // Arrange
        using var context = CreateInMemoryContext();
        var service = new ValidationService(context);

        var speciality = new Speciality { Name = "Cardiology" };
        var clinic = new Clinic { Name = "Test Clinic", Address = "123 St", PhoneNumber = "+47 123" };
        var category = new Category { Name = "Consultation", Description = "Test" };
        var patient = new Patient
        {
            FirstName = "John",
            LastName = "Doe",
            DateOfBirth = new DateTime(1990, 1, 1),
            Email = "test@test.com"
        };

        context.Specialities.Add(speciality);
        context.Clinics.Add(clinic);
        context.Categories.Add(category);
        context.Patients.Add(patient);
        await context.SaveChangesAsync();

        var doctor = new Doctor
        {
            FirstName = "Jane",
            LastName = "Smith",
            Email = "jane@clinic.com",
            PhoneNumber = "+47 123 45 678",
            SpecialityId = speciality.Id,
            ClinicId = clinic.Id
        };
        context.Doctors.Add(doctor);
        await context.SaveChangesAsync();

        context.Appointments.Add(new Appointment
        {
            PatientId = patient.Id,
            DoctorId = doctor.Id,
            CategoryId = category.Id,
            ClinicId = clinic.Id,
            AppointmentDate = DateTimeOffset.Now.AddDays(1),
            DurationMinutes = 30
        });
        await context.SaveChangesAsync();

        // Act
        var (hasDependencies, _) = await service.CheckDeletionDependenciesAsync(EntityType.Doctor, doctor.Id);

        // Assert
        Assert.True(hasDependencies);
    }

    [Fact]
    public async Task CheckDeletionDependencies_Doctor_WhenNoAppointments_ReturnsFalse()
    {
        // Arrange
        using var context = CreateInMemoryContext();
        var service = new ValidationService(context);

        var speciality = new Speciality { Name = "Cardiology" };
        var clinic = new Clinic { Name = "Test Clinic", Address = "123 St", PhoneNumber = "+47 123" };
        context.Specialities.Add(speciality);
        context.Clinics.Add(clinic);
        await context.SaveChangesAsync();

        var doctor = new Doctor
        {
            FirstName = "Jane",
            LastName = "Smith",
            Email = "jane@clinic.com",
            PhoneNumber = "+47 123 45 678",
            SpecialityId = speciality.Id,
            ClinicId = clinic.Id
        };
        context.Doctors.Add(doctor);
        await context.SaveChangesAsync();

        // Act
        var (hasDependencies, _) = await service.CheckDeletionDependenciesAsync(EntityType.Doctor, doctor.Id);

        // Assert
        Assert.False(hasDependencies);
    }

    [Fact]
    public async Task CheckDeletionDependencies_Clinic_WhenDoctorsExist_ReturnsTrue()
    {
        // Arrange
        using var context = CreateInMemoryContext();
        var service = new ValidationService(context);

        var speciality = new Speciality { Name = "Cardiology" };
        var clinic = new Clinic { Name = "Test Clinic", Address = "123 St", PhoneNumber = "+47 123" };
        context.Specialities.Add(speciality);
        context.Clinics.Add(clinic);
        await context.SaveChangesAsync();

        context.Doctors.Add(new Doctor
        {
            FirstName = "Jane",
            LastName = "Smith",
            Email = "jane@clinic.com",
            PhoneNumber = "+47 123 45 678",
            SpecialityId = speciality.Id,
            ClinicId = clinic.Id
        });
        await context.SaveChangesAsync();

        // Act
        var (hasDependencies, _) = await service.CheckDeletionDependenciesAsync(EntityType.Clinic, clinic.Id);

        // Assert
        Assert.True(hasDependencies);
    }

    [Fact]
    public async Task CheckDeletionDependencies_Speciality_WhenDoctorsExist_ReturnsTrue()
    {
        // Arrange
        using var context = CreateInMemoryContext();
        var service = new ValidationService(context);

        var speciality = new Speciality { Name = "Cardiology" };
        var clinic = new Clinic { Name = "Test Clinic", Address = "123 St", PhoneNumber = "+47 123" };
        context.Specialities.Add(speciality);
        context.Clinics.Add(clinic);
        await context.SaveChangesAsync();

        context.Doctors.Add(new Doctor
        {
            FirstName = "Jane",
            LastName = "Smith",
            Email = "jane@clinic.com",
            PhoneNumber = "+47 123 45 678",
            SpecialityId = speciality.Id,
            ClinicId = clinic.Id
        });
        await context.SaveChangesAsync();

        // Act
        var (hasDependencies, _) = await service.CheckDeletionDependenciesAsync(EntityType.Speciality, speciality.Id);

        // Assert
        Assert.True(hasDependencies);
    }

    [Fact]
    public async Task ValidateForeignKeys_WhenAllExist_ReturnsValid()
    {
        // Arrange
        using var context = CreateInMemoryContext();
        var service = new ValidationService(context);

        var speciality = new Speciality { Name = "Cardiology" };
        var clinic = new Clinic { Name = "Test Clinic", Address = "123 St", PhoneNumber = "+47 123" };
        var category = new Category { Name = "Consultation", Description = "Test" };
        var patient = new Patient { FirstName = "John", LastName = "Doe", DateOfBirth = new DateTime(1990, 1, 1) };
        var doctor = new Doctor
        {
            FirstName = "Jane",
            LastName = "Smith",
            Email = "jane@clinic.com",
            PhoneNumber = "+47 123 45 678",
            SpecialityId = 1,
            ClinicId = 1
        };

        context.Specialities.Add(speciality);
        context.Clinics.Add(clinic);
        context.Categories.Add(category);
        context.Patients.Add(patient);
        context.Doctors.Add(doctor);
        await context.SaveChangesAsync();

        // Act
        var (isValid, errorMessage) = await service.ValidateForeignKeysAsync(
            patientId: patient.Id,
            doctorId: doctor.Id,
            categoryId: category.Id,
            clinicId: clinic.Id);

        // Assert
        Assert.True(isValid);
        Assert.Null(errorMessage);
    }

    [Fact]
    public async Task ValidateForeignKeys_WhenDoctorDoesNotExist_ReturnsInvalid()
    {
        // Arrange
        using var context = CreateInMemoryContext();
        var service = new ValidationService(context);

        // Act
        var (isValid, errorMessage) = await service.ValidateForeignKeysAsync(doctorId: 999);

        // Assert
        Assert.False(isValid);
        Assert.NotNull(errorMessage);
    }
}