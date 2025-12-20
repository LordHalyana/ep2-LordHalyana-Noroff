using ClinicAPI.DTOs.Patients;
using ClinicAPI.DTOs.Categories;
using ClinicAPI.DTOs.Clinics;
using ClinicAPI.DTOs.Specialities;
using ClinicAPI.DTOs.Doctors;
using ClinicAPI.DTOs.Appointments;
using ClinicAPI.Mapping;
using ClinicAPI.Models;

namespace ClinicAPI.Tests;

public class MapperTests
{
    [Fact]
    public void PatientMapper_ToResponseDto_MapsAllProperties()
    {
        // Arrange
        var patient = new Patient
        {
            Id = 1,
            FirstName = "John",
            LastName = "Doe",
            DateOfBirth = new DateTime(1990, 5, 15),
            Email = "john.doe@example.com"
        };

        // Act
        var dto = PatientMapper.ToResponseDto(patient);

        // Assert
        Assert.Equal(patient.Id, dto.Id);
        Assert.Equal(patient.FirstName, dto.FirstName);
        Assert.Equal(patient.LastName, dto.LastName);
        Assert.Equal(patient.DateOfBirth, dto.DateOfBirth);
        Assert.Equal(patient.Email, dto.Email);
    }

    [Fact]
    public void PatientMapper_ToEntity_MapsAllProperties()
    {
        // Arrange
        var createDto = new CreatePatientDto
        {
            FirstName = "Jane",
            LastName = "Smith",
            DateOfBirth = new DateTime(1985, 3, 20),
            Email = "jane.smith@example.com"
        };

        // Act
        var entity = PatientMapper.ToEntity(createDto);

        // Assert
        Assert.Equal(createDto.FirstName, entity.FirstName);
        Assert.Equal(createDto.LastName, entity.LastName);
        Assert.Equal(createDto.DateOfBirth, entity.DateOfBirth);
        Assert.Equal(createDto.Email, entity.Email);
    }

    [Fact]
    public void CategoryMapper_ToResponseDto_MapsAllProperties()
    {
        // Arrange
        var category = new Category
        {
            Id = 1,
            Name = "Consultation",
            Description = "General medical consultation"
        };

        // Act
        var dto = CategoryMapper.ToResponseDto(category);

        // Assert
        Assert.Equal(category.Id, dto.Id);
        Assert.Equal(category.Name, dto.Name);
        Assert.Equal(category.Description, dto.Description);
    }

    [Fact]
    public void CategoryMapper_ToEntity_MapsAllProperties()
    {
        // Arrange
        var createDto = new CreateCategoryDto
        {
            Name = "Surgery",
            Description = "Surgical procedures"
        };

        // Act
        var entity = CategoryMapper.ToEntity(createDto);

        // Assert
        Assert.Equal(createDto.Name, entity.Name);
        Assert.Equal(createDto.Description, entity.Description);
    }

    [Fact]
    public void ClinicMapper_ToResponseDto_MapsAllProperties()
    {
        // Arrange
        var clinic = new Clinic
        {
            Id = 1,
            Name = "Downtown Medical",
            Address = "123 Main St",
            PhoneNumber = "+47 123 45 678"
        };

        // Act
        var dto = ClinicMapper.ToResponseDto(clinic);

        // Assert
        Assert.Equal(clinic.Id, dto.Id);
        Assert.Equal(clinic.Name, dto.Name);
        Assert.Equal(clinic.Address, dto.Address);
        Assert.Equal(clinic.PhoneNumber, dto.PhoneNumber);
    }

    [Fact]
    public void ClinicMapper_ToEntity_MapsAllProperties()
    {
        // Arrange
        var createDto = new CreateClinicDto
        {
            Name = "Uptown Medical",
            Address = "456 Oak Ave",
            PhoneNumber = "+47 234 56 789"
        };

        // Act
        var entity = ClinicMapper.ToEntity(createDto);

        // Assert
        Assert.Equal(createDto.Name, entity.Name);
        Assert.Equal(createDto.Address, entity.Address);
        Assert.Equal(createDto.PhoneNumber, entity.PhoneNumber);
    }

    [Fact]
    public void SpecialityMapper_ToResponseDto_MapsAllProperties()
    {
        // Arrange
        var speciality = new Speciality
        {
            Id = 1,
            Name = "Cardiology"
        };

        // Act
        var dto = SpecialityMapper.ToResponseDto(speciality);

        // Assert
        Assert.Equal(speciality.Id, dto.Id);
        Assert.Equal(speciality.Name, dto.Name);
    }

    [Fact]
    public void SpecialityMapper_ToEntity_MapsAllProperties()
    {
        // Arrange
        var createDto = new CreateSpecialityDto
        {
            Name = "Neurology"
        };

        // Act
        var entity = SpecialityMapper.ToEntity(createDto);

        // Assert
        Assert.Equal(createDto.Name, entity.Name);
    }

    [Fact]
    public void DoctorMapper_ToSearchResponseDto_MapsFullNameCorrectly()
    {
        // Arrange
        var doctor = new Doctor
        {
            Id = 1,
            FirstName = "Sarah",
            LastName = "Johnson",
            Email = "sarah.johnson@clinic.com",
            PhoneNumber = "+47 123 45 678",
            Speciality = new Speciality { Name = "Cardiology" },
            Clinic = new Clinic
            {
                Name = "Downtown Medical",
                Address = "123 Main St",
                PhoneNumber = "+47 234 56 789"
            }
        };

        // Act
        var dto = DoctorMapper.ToSearchResponseDto(doctor);

        // Assert
        Assert.Equal("Sarah Johnson", dto.FullName);
        Assert.Equal("Cardiology", dto.SpecialityName);
        Assert.Equal("Downtown Medical", dto.ClinicName);
    }
}
