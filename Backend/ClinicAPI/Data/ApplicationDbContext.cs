using Microsoft.EntityFrameworkCore;
using ClinicAPI.Models;

namespace ClinicAPI.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Patient> Patients { get; set; }
    public DbSet<Doctor> Doctors { get; set; }
    public DbSet<Appointment> Appointments { get; set; }
    public DbSet<Clinic> Clinics { get; set; }
    public DbSet<Speciality> Specialities { get; set; }
    public DbSet<Category> Categories { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Speciality>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.HasIndex(e => e.Name).IsUnique();
        });

        modelBuilder.Entity<Clinic>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Address).IsRequired().HasMaxLength(500);
            entity.Property(e => e.PhoneNumber).IsRequired().HasMaxLength(20);
        });

        modelBuilder.Entity<Doctor>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.FirstName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.LastName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(200);
            entity.Property(e => e.PhoneNumber).IsRequired().HasMaxLength(20);

            entity.HasOne(e => e.Speciality)
                .WithMany(s => s.Doctors)
                .HasForeignKey(e => e.SpecialityId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Clinic)
                .WithMany(c => c.Doctors)
                .HasForeignKey(e => e.ClinicId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Description).HasMaxLength(500);
        });

        modelBuilder.Entity<Patient>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.FirstName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.LastName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Email).HasMaxLength(200); // Optional
            entity.Property(e => e.DateOfBirth).IsRequired();
        });

        modelBuilder.Entity<Appointment>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.AppointmentDate).IsRequired();
            entity.Property(e => e.DurationMinutes).IsRequired();
            entity.Property(e => e.CreatedAt).IsRequired();

            // Patient cascade: deleting a patient also deletes their appointments
            entity.HasOne(e => e.Patient)
                .WithMany(p => p.Appointments)
                .HasForeignKey(e => e.PatientId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Doctor)
                .WithMany(d => d.Appointments)
                .HasForeignKey(e => e.DoctorId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Category)
                .WithMany(c => c.Appointments)
                .HasForeignKey(e => e.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Clinic)
                .WithMany(c => c.Appointments)
                .HasForeignKey(e => e.ClinicId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Seed data for development only
#if DEBUG
        SeedData(modelBuilder);
#endif
    }

    private void SeedData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Speciality>().HasData(
            new Speciality { Id = 1, Name = "Cardiology" },
            new Speciality { Id = 2, Name = "Dermatology" },
            new Speciality { Id = 3, Name = "Pediatrics" },
            new Speciality { Id = 4, Name = "Orthopedics" },
            new Speciality { Id = 5, Name = "General Practice" }
        );

        modelBuilder.Entity<Clinic>().HasData(
            new Clinic
            {
                Id = 1,
                Name = "Downtown Medical Center",
                Address = "123 Main Street, Oslo",
                PhoneNumber = "+47 22 00 00 00"
            },
            new Clinic
            {
                Id = 2,
                Name = "Northside Health Clinic",
                Address = "456 North Avenue, Bergen",
                PhoneNumber = "+47 55 00 00 00"
            },
            new Clinic
            {
                Id = 3,
                Name = "Eastside Family Practice",
                Address = "789 East Road, Trondheim",
                PhoneNumber = "+47 73 00 00 00"
            }
        );

        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Check-up", Description = "Regular health check-up" },
            new Category { Id = 2, Name = "Consultation", Description = "Medical consultation" },
            new Category { Id = 3, Name = "Follow-up", Description = "Follow-up appointment" },
            new Category { Id = 4, Name = "Emergency", Description = "Emergency visit" },
            new Category { Id = 5, Name = "Vaccination", Description = "Vaccination appointment" }
        );

        modelBuilder.Entity<Doctor>().HasData(
            new Doctor
            {
                Id = 1,
                FirstName = "Anna",
                LastName = "Hansen",
                Email = "anna.hansen@clinic.no",
                PhoneNumber = "+47 900 00 001",
                SpecialityId = 1,
                ClinicId = 1
            },
            new Doctor
            {
                Id = 2,
                FirstName = "Erik",
                LastName = "Johansen",
                Email = "erik.johansen@clinic.no",
                PhoneNumber = "+47 900 00 002",
                SpecialityId = 2,
                ClinicId = 1
            },
            new Doctor
            {
                Id = 3,
                FirstName = "Maria",
                LastName = "Olsen",
                Email = "maria.olsen@clinic.no",
                PhoneNumber = "+47 900 00 003",
                SpecialityId = 3,
                ClinicId = 2
            },
            new Doctor
            {
                Id = 4,
                FirstName = "Lars",
                LastName = "Berg",
                Email = "lars.berg@clinic.no",
                PhoneNumber = "+47 900 00 004",
                SpecialityId = 4,
                ClinicId = 2
            },
            new Doctor
            {
                Id = 5,
                FirstName = "Ingrid",
                LastName = "Pettersen",
                Email = "ingrid.pettersen@clinic.no",
                PhoneNumber = "+47 900 00 005",
                SpecialityId = 5,
                ClinicId = 3
            },
            new Doctor
            {
                Id = 6,
                FirstName = "John",
                LastName = "Smith",
                Email = "john.smith@clinic.no",
                PhoneNumber = "+47 900 00 006",
                SpecialityId = 1,
                ClinicId = 3
            }
        );

        modelBuilder.Entity<Patient>().HasData(
            new Patient
            {
                Id = 1,
                FirstName = "Ole",
                LastName = "Nordmann",
                Email = "ole.nordmann@email.no",
                DateOfBirth = new DateTime(1985, 5, 15)
            },
            new Patient
            {
                Id = 2,
                FirstName = "Kari",
                LastName = "Nordmann",
                Email = "kari.nordmann@email.no",
                DateOfBirth = new DateTime(1990, 8, 22)
            },
            new Patient
            {
                Id = 3,
                FirstName = "Per",
                LastName = "Hansen",
                Email = "per.hansen@email.no",
                DateOfBirth = new DateTime(1978, 3, 10)
            }
        );

        modelBuilder.Entity<Appointment>().HasData(
            new Appointment
            {
                Id = 1,
                PatientId = 1,
                DoctorId = 1,
                CategoryId = 1,
                ClinicId = 1,
                AppointmentDate = new DateTimeOffset(2025, 12, 5, 10, 0, 0, TimeSpan.Zero),
                DurationMinutes = 30,
                CreatedAt = DateTimeOffset.UtcNow
            },
            new Appointment
            {
                Id = 2,
                PatientId = 2,
                DoctorId = 3,
                CategoryId = 2,
                ClinicId = 2,
                AppointmentDate = new DateTimeOffset(2025, 12, 6, 14, 0, 0, TimeSpan.Zero),
                DurationMinutes = 45,
                CreatedAt = DateTimeOffset.UtcNow
            },
            new Appointment
            {
                Id = 3,
                PatientId = 3,
                DoctorId = 5,
                CategoryId = 1,
                ClinicId = 3,
                AppointmentDate = new DateTimeOffset(2025, 12, 7, 9, 30, 0, TimeSpan.Zero),
                DurationMinutes = 30,
                CreatedAt = DateTimeOffset.UtcNow
            }
        );
    }
}
