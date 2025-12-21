![](http://images.restapi.co.za/pvt/Noroff-64.png)

# Noroff

# Back-end Development Year 2

# Clinic Appointment Booking System - Backend API

This is the backend REST API for the Clinic Appointment Booking System, built with ASP.NET Core 9.0 and Entity Framework Core.

## 🚀 Getting Started

### Prerequisites

- .NET 9.0 SDK
- MySQL Server
- Visual Studio 2022, Rider, or VS Code

### Opening the Project

**Option 1: Open Solution (Recommended)**

```bash
# From repository root
start jan25ft-ep2-LordHalyana.sln
```

This opens both Backend and Test projects in your IDE.

**Option 2: Open Backend Only**

```bash
cd Backend/ClinicAPI
code .
```

### Running the Application

1. Update the connection string in `appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "server=localhost;database=clinicdb;user=root;password=yourpassword"
}
```

2. Run the application:

```bash
cd ClinicAPI
dotnet run
```

3. Access Swagger documentation at: `http://localhost:5049/doc`
   - Port can be configured in `appsettings.json` under `Kestrel:Endpoints:Http:Url`
   - Swagger route is configured to `/doc` in `Program.cs`

---

## ENDPOINTS

<details>
<summary><b>📅 Appointments</b></summary>

#### Get All Appointments

- **Method**: `GET`
- **URL**: `/api/Appointments`
- **Description**: Returns a list of all appointments with patient, doctor, category, and clinic information
- **Response**: `200 OK` - Array of `AppointmentResponseDto`

#### Get Appointment by ID

- **Method**: `GET`
- **URL**: `/api/Appointments/{id}`
- **Description**: Returns a specific appointment by ID
- **Parameters**:
  - `id` (int) - Appointment ID
- **Response**:
  - `200 OK` - `AppointmentResponseDto`
  - `404 Not Found` - Appointment not found

#### Create Appointment

- **Method**: `POST`
- **URL**: `/api/Appointments`
- **Description**: Creates a new appointment with conflict detection
- **Request Body**: `CreateAppointmentDto`
  ```json
  {
    "patientId": 1,
    "doctorId": 2,
    "categoryId": 1,
    "clinicId": 1,
    "appointmentDate": "2025-12-25T10:00:00",
    "durationMinutes": 30
  }
  ```
- **Response**:
  - `201 Created` - `AppointmentResponseDto`
  - `400 Bad Request` - Validation error or time conflict

#### Update Appointment

- **Method**: `PUT`
- **URL**: `/api/Appointments/{id}`
- **Description**: Updates an existing appointment
- **Parameters**:
  - `id` (int) - Appointment ID
- **Request Body**: `UpdateAppointmentDto`
- **Response**:
  - `200 OK` - `AppointmentResponseDto`
  - `404 Not Found` - Appointment not found
  - `400 Bad Request` - Validation error

#### Get Unavailable Time Slots

- **Method**: `GET`
- **URL**: `/api/Appointments/unavailable-slots?doctorId={doctorId}&date={date}`
- **Description**: Returns all booked time slots for a specific doctor on a specific date
- **Query Parameters**:
  - `doctorId` (int) - Doctor ID (required)
  - `date` (string) - Target date in YYYY-MM-DD format (required)
- **Response**:
  - `200 OK` - Array of `UnavailableSlotDto`
    ```json
    [
      {
        "startTime": "2025-12-25T10:00:00",
        "endTime": "2025-12-25T10:30:00",
        "durationMinutes": 30
      }
    ]
    ```
  - `400 Bad Request` - Invalid parameters or date format

#### Delete Appointment

- **Method**: `DELETE`
- **URL**: `/api/Appointments/{id}`
- **Description**: Deletes an appointment
- **Parameters**:
  - `id` (int) - Appointment ID
- **Response**:
  - `200 OK` - Success message
  - `404 Not Found` - Appointment not found

</details>

<details>
<summary><b>👨‍⚕️ Doctors</b></summary>

#### Get All Doctors

- **Method**: `GET`
- **URL**: `/api/Doctors`
- **Description**: Returns a list of all doctors with their speciality and clinic information
- **Response**: `200 OK` - Array of `DoctorResponseDto`

#### Get Doctor by ID

- **Method**: `GET`
- **URL**: `/api/Doctors/{id}`
- **Description**: Returns a specific doctor by ID
- **Parameters**:
  - `id` (int) - Doctor ID
- **Response**:
  - `200 OK` - `DoctorResponseDto`
  - `404 Not Found` - Doctor not found

#### Search Doctors

- **Method**: `GET`
- **URL**: `/api/Doctors/search?name={name}`
- **Description**: Searches for doctors by first name or last name
- **Query Parameters**:
  - `name` (string) - Search term (required)
- **Response**:
  - `200 OK` - Array of `DoctorSearchResponseDto` (includes full name, clinic name, speciality name)
  - `400 Bad Request` - Name parameter is empty
  - `404 Not Found` - No doctors found matching the search

#### Create Doctor

- **Method**: `POST`
- **URL**: `/api/Doctors`
- **Description**: Creates a new doctor
- **Request Body**: `CreateDoctorDto`
  ```json
  {
    "firstName": "John",
    "lastName": "Smith",
    "email": "john.smith@clinic.com",
    "phoneNumber": "+47 123 45 678",
    "specialityId": 1,
    "clinicId": 1,
    "categoryId": 1
  }
  ```
- **Response**:
  - `201 Created` - `DoctorResponseDto`
  - `400 Bad Request` - Validation error or duplicate email

#### Update Doctor

- **Method**: `PUT`
- **URL**: `/api/Doctors/{id}`
- **Description**: Updates an existing doctor
- **Parameters**:
  - `id` (int) - Doctor ID
- **Request Body**: `UpdateDoctorDto`
- **Response**:
  - `200 OK` - `DoctorResponseDto`
  - `404 Not Found` - Doctor not found
  - `400 Bad Request` - Validation error

#### Delete Doctor

- **Method**: `DELETE`
- **URL**: `/api/Doctors/{id}`
- **Description**: Deletes a doctor (only if they have no appointments)
- **Parameters**:
  - `id` (int) - Doctor ID
- **Response**:
  - `200 OK` - Success message
  - `404 Not Found` - Doctor not found
  - `400 Bad Request` - Doctor has existing appointments

</details>

<details>
<summary><b>🧑‍🤝‍🧑 Patients</b></summary>

#### Get All Patients

- **Method**: `GET`
- **URL**: `/api/Patients`
- **Description**: Returns a list of all patients
- **Response**: `200 OK` - Array of `PatientResponseDto`

#### Get Patient by ID

- **Method**: `GET`
- **URL**: `/api/Patients/{id}`
- **Description**: Returns a specific patient by ID
- **Parameters**:
  - `id` (int) - Patient ID
- **Response**:
  - `200 OK` - `PatientResponseDto`
  - `404 Not Found` - Patient not found

#### Lookup Patient

- **Method**: `GET`
- **URL**: `/api/Patients/lookup?firstName={firstName}&lastName={lastName}&dateOfBirth={dateOfBirth}`
- **Description**: Finds a patient by personal information
- **Query Parameters**:
  - `firstName` (string) - Patient's first name
  - `lastName` (string) - Patient's last name
  - `dateOfBirth` (string) - Patient's date of birth (YYYY-MM-DD)
- **Response**:
  - `200 OK` - `PatientResponseDto`
  - `404 Not Found` - Patient not found
  - `400 Bad Request` - Invalid parameters

#### Create Patient

- **Method**: `POST`
- **URL**: `/api/Patients`
- **Description**: Creates a new patient
- **Request Body**: `CreatePatientDto`
  ```json
  {
    "firstName": "Jane",
    "lastName": "Doe",
    "dateOfBirth": "1990-05-15",
    "email": "jane.doe@example.com"
  }
  ```
- **Response**:
  - `201 Created` - `PatientResponseDto`
  - `400 Bad Request` - Validation error or duplicate email

#### Update Patient

- **Method**: `PUT`
- **URL**: `/api/Patients/{id}`
- **Description**: Updates an existing patient
- **Parameters**:
  - `id` (int) - Patient ID
- **Request Body**: `CreatePatientDto`
- **Response**:
  - `200 OK` - `PatientResponseDto`
  - `404 Not Found` - Patient not found
  - `400 Bad Request` - Validation error

#### Delete Patient

- **Method**: `DELETE`
- **URL**: `/api/Patients/{id}`
- **Description**: Deletes a patient (only if they have no appointments)
- **Parameters**:
  - `id` (int) - Patient ID
- **Response**:
  - `200 OK` - Success message
  - `404 Not Found` - Patient not found
  - `400 Bad Request` - Patient has existing appointments

</details>

<details>
<summary><b>🏥 Clinics</b></summary>

#### Get All Clinics

- **Method**: `GET`
- **URL**: `/api/Clinics`
- **Description**: Returns a list of all clinics
- **Response**: `200 OK` - Array of `ClinicResponseDto`

#### Get Clinic by ID

- **Method**: `GET`
- **URL**: `/api/Clinics/{id}`
- **Description**: Returns a specific clinic by ID
- **Parameters**:
  - `id` (int) - Clinic ID
- **Response**:
  - `200 OK` - `ClinicResponseDto`
  - `404 Not Found` - Clinic not found

#### Create Clinic

- **Method**: `POST`
- **URL**: `/api/Clinics`
- **Description**: Creates a new clinic
- **Request Body**: `CreateClinicDto`
  ```json
  {
    "name": "Downtown Medical Center",
    "address": "123 Main Street, Oslo",
    "phoneNumber": "+47 234 56 789"
  }
  ```
- **Response**:
  - `201 Created` - `ClinicResponseDto`
  - `400 Bad Request` - Validation error

#### Update Clinic

- **Method**: `PUT`
- **URL**: `/api/Clinics/{id}`
- **Description**: Updates an existing clinic
- **Parameters**:
  - `id` (int) - Clinic ID
- **Request Body**: `CreateClinicDto`
- **Response**:
  - `200 OK` - `ClinicResponseDto`
  - `404 Not Found` - Clinic not found

#### Delete Clinic

- **Method**: `DELETE`
- **URL**: `/api/Clinics/{id}`
- **Description**: Deletes a clinic (only if it has no doctors or appointments)
- **Parameters**:
  - `id` (int) - Clinic ID
- **Response**:
  - `200 OK` - Success message
  - `404 Not Found` - Clinic not found
  - `400 Bad Request` - Clinic has dependencies

</details>

<details>
<summary><b>📂 Categories</b></summary>

#### Get All Categories

- **Method**: `GET`
- **URL**: `/api/Categories`
- **Description**: Returns a list of all appointment categories
- **Response**: `200 OK` - Array of `CategoryResponseDto`

#### Get Category by ID

- **Method**: `GET`
- **URL**: `/api/Categories/{id}`
- **Description**: Returns a specific category by ID
- **Parameters**:
  - `id` (int) - Category ID
- **Response**:
  - `200 OK` - `CategoryResponseDto`
  - `404 Not Found` - Category not found

#### Create Category

- **Method**: `POST`
- **URL**: `/api/Categories`
- **Description**: Creates a new category
- **Request Body**: `CreateCategoryDto`
  ```json
  {
    "name": "Consultation",
    "description": "General medical consultation"
  }
  ```
- **Response**:
  - `201 Created` - `CategoryResponseDto`
  - `400 Bad Request` - Validation error or duplicate name

#### Update Category

- **Method**: `PUT`
- **URL**: `/api/Categories/{id}`
- **Description**: Updates an existing category
- **Parameters**:
  - `id` (int) - Category ID
- **Request Body**: `CreateCategoryDto`
- **Response**:
  - `200 OK` - `CategoryResponseDto`
  - `404 Not Found` - Category not found

#### Delete Category

- **Method**: `DELETE`
- **URL**: `/api/Categories/{id}`
- **Description**: Deletes a category (only if it has no appointments)
- **Parameters**:
  - `id` (int) - Category ID
- **Response**:
  - `200 OK` - Success message
  - `404 Not Found` - Category not found
  - `400 Bad Request` - Category has dependencies

</details>

<details>
<summary><b>🎯 Specialities</b></summary>

#### Get All Specialities

- **Method**: `GET`
- **URL**: `/api/Specialities`
- **Description**: Returns a list of all medical specialities
- **Response**: `200 OK` - Array of `SpecialityResponseDto`

#### Get Speciality by ID

- **Method**: `GET`
- **URL**: `/api/Specialities/{id}`
- **Description**: Returns a specific speciality by ID
- **Parameters**:
  - `id` (int) - Speciality ID
- **Response**:
  - `200 OK` - `SpecialityResponseDto`
  - `404 Not Found` - Speciality not found

#### Create Speciality

- **Method**: `POST`
- **URL**: `/api/Specialities`
- **Description**: Creates a new speciality
- **Request Body**: `CreateSpecialityDto`
  ```json
  {
    "name": "Cardiology"
  }
  ```
- **Response**:
  - `201 Created` - `SpecialityResponseDto`
  - `400 Bad Request` - Validation error or duplicate name

#### Update Speciality

- **Method**: `PUT`
- **URL**: `/api/Specialities/{id}`
- **Description**: Updates an existing speciality
- **Parameters**:
  - `id` (int) - Speciality ID
- **Request Body**: `CreateSpecialityDto`
- **Response**:
  - `200 OK` - `SpecialityResponseDto`
  - `404 Not Found` - Speciality not found

#### Delete Speciality

- **Method**: `DELETE`
- **URL**: `/api/Specialities/{id}`
- **Description**: Deletes a speciality (only if it has no doctors)
- **Parameters**:
  - `id` (int) - Speciality ID
- **Response**:
  - `200 OK` - Success message
  - `404 Not Found` - Speciality not found
  - `400 Bad Request` - Speciality has dependencies

</details>

---

## REFERENCES

### Learning Resources

- **Microsoft ASP.NET Core Documentation**: https://learn.microsoft.com/en-us/aspnet/core/
  - Used for understanding ASP.NET Core fundamentals, middleware, and dependency injection
- **Entity Framework Core Documentation**: https://learn.microsoft.com/en-us/ef/core/
  - Used for Code-First migrations, relationships, and query optimization
- **Microsoft C# Documentation**: https://learn.microsoft.com/en-us/dotnet/csharp/
  - Used for C# language features and best practices

### Code Assistance

- **GitHub Copilot**: Used throughout the project for:
  - Code completion and suggestions
  - Refactoring assistance
  - Documentation generation
  - Debugging
  - In-depth code analysis and quality reviews

**Common Copilot Analysis Prompt:**

The following prompt was used extensively for in-depth code analysis:

> In the docs folder, update in-depth analysis files (a total of 7 different .md files).  
> Let's identify:
>
> - Duplicated code
> - Bad practices
> - Design flaws
> - What we should make into components
> - Suggestions for styling/theming consistency
> - Deprecated/unused code
> - Overengineering
>
> **Key Principles Applied:**
>
> 1. YAGNI - You Aren't Gonna Need It
> 2. KISS - Keep It Simple, Stupid
> 3. Assignment Focus - Meet requirements, don't go overboard
> 4. Professional Quality - High standards without over-engineering
> 5. Maintainability - Simple code is maintainable code

This prompt helped identify areas for improvement while maintaining focus on assignment requirements and avoiding unnecessary complexity.

<details>
<summary><b>Files analyzed and improved with GitHub Copilot</b></summary>

#### Controllers (6 files)

- `AppointmentsController.cs` - CRUD operations, unavailable slots endpoint, conflict detection
- `DoctorsController.cs` - CRUD operations, doctor search endpoint
- `PatientsController.cs` - CRUD operations, patient lookup endpoint
- `CategoriesController.cs` - CRUD operations for appointment categories
- `ClinicsController.cs` - CRUD operations for clinics
- `SpecialitiesController.cs` - CRUD operations for medical specialities

#### Services (4 files)

- `AppointmentService.cs` - Appointment conflict detection and validation logic
- `IAppointmentService.cs` - Service interface
- `Validation/ValidationService.cs` - Generic entity validation (duplicates, dependencies)
- `Validation/IValidationService.cs` - Validation service interface

#### Data (1 file)

- `ApplicationDbContext.cs` - EF Core DbContext with entity configurations

#### Models (7 files)

- `Appointment.cs` - Appointment entity with relationships
- `Doctor.cs` - Doctor entity with speciality and clinic relationships
- `Patient.cs` - Patient entity with validations
- `Category.cs` - Appointment category entity
- `Clinic.cs` - Clinic entity with address information
- `Speciality.cs` - Medical speciality entity
- `EntityType.cs` - Enum for validation service

#### DTOs (19 files)

**Appointments** (4 files)

- `AppointmentResponseDto.cs` - Full appointment details with navigation properties
- `CreateAppointmentDto.cs` - Create appointment request
- `UpdateAppointmentDto.cs` - Update appointment request
- `UnavailableSlotDto.cs` - Unavailable time slot response

**Doctors** (4 files)

- `DoctorResponseDto.cs` - Full doctor details
- `CreateDoctorDto.cs` - Create doctor request
- `UpdateDoctorDto.cs` - Update doctor request
- `DoctorSearchResponseDto.cs` - Search result with full name and related entities

**Patients** (3 files)

- `PatientResponseDto.cs` - Patient details
- `CreatePatientDto.cs` - Create/update patient request
- `UpdatePatientDto.cs` - Update patient request

**Categories** (2 files)

- `CategoryResponseDto.cs` - Category details
- `CreateCategoryDto.cs` - Create/update category request

**Clinics** (2 files)

- `ClinicResponseDto.cs` - Clinic details
- `CreateClinicDto.cs` - Create/update clinic request

**Specialities** (2 files)

- `SpecialityResponseDto.cs` - Speciality details
- `CreateSpecialityDto.cs` - Create/update speciality request

**Common** (2 files)

- `ErrorResponseDto.cs` - Standardized error responses
- `SuccessResponseDto.cs` - Standardized success responses

#### Mapping (6 files)

- `AppointmentMapper.cs` - Entity ↔ DTO mapping for appointments
- `DoctorMapper.cs` - Entity ↔ DTO mapping for doctors
- `PatientMapper.cs` - Entity ↔ DTO mapping for patients
- `CategoryMapper.cs` - Entity ↔ DTO mapping for categories
- `ClinicMapper.cs` - Entity ↔ DTO mapping for clinics
- `SpecialityMapper.cs` - Entity ↔ DTO mapping for specialities

#### Constants (2 files)

- `ErrorMessages.cs` - Centralized error message constants
- `AppointmentConstants.cs` - Appointment-related constants

#### Migrations (3 files)

- `20251130210203_InitialCreateWithSeedData.cs` - Initial migration with seed data
- `20251130210203_InitialCreateWithSeedData.Designer.cs` - Migration designer metadata
- `ApplicationDbContextModelSnapshot.cs` - Current database schema snapshot

#### Configuration (1 file)

- `Program.cs` - Application startup, dependency injection, Swagger configuration

#### Tests (2 files)

- `MapperTests.cs` - Unit tests for all DTO ↔ Entity mappers (9 tests)
- `ValidationServiceTests.cs` - Unit tests for duplicate detection and dependency checking (10 tests)

**Total: 54 files** analyzed and enhanced with GitHub Copilot assistance

</details>

### Third-Party Libraries

All packages used are official Microsoft packages:

- `Microsoft.EntityFrameworkCore` (9.0.0)
- `Microsoft.EntityFrameworkCore.Design` (9.0.0)
- `Pomelo.EntityFrameworkCore.MySql` (9.0.0) - MySQL provider for EF Core
- `Swashbuckle.AspNetCore` (7.2.0) - Swagger/OpenAPI documentation

### Acknowledgments

This project was completed as **individual work** for Noroff EP2.

No code was directly copied from other students or external sources beyond what is documented above.

---

## 🧪 TESTING

### Running Tests

**From Solution:**

```bash
# From repository root
dotnet test
```

**From Test Project:**

```bash
cd Backend/ClinicAPI.Tests
dotnet test
```

### Test Coverage

This project includes automated tests to verify:

- ✅ Data Transfer Object (DTO) mappings work correctly (9 tests)
- ✅ Duplicate email detection (assignment requirement) (3 tests)
- ✅ Dependency checking before deletion (assignment requirement) (6 tests)
- ✅ Foreign key validation (1 test)

**Test Statistics:**

- **Total Tests:** 19 (all passing ✅)
- **Test Files:** 2 (MapperTests.cs, ValidationServiceTests.cs)
- **Framework:** xUnit with InMemory database
- **Overall Coverage:** Focused on assignment-required validations

### Test Framework

- **xUnit** - Test framework
- **Microsoft.EntityFrameworkCore.InMemory** - In-memory database for isolated testing

### Why Test?

While the assignment does not explicitly require tests, they provide:

- ✅ Verification that assignment requirements actually work
- ✅ Protection against breaking changes
- ✅ Confidence in code correctness before submission

---

## 📋 Project Structure

```
Backend/
├── ClinicAPI/              # Main Web API project
│   ├── Controllers/        # 6 REST API controllers
│   ├── Services/           # Business logic layer (4 files)
│   ├── Data/               # DbContext and database configuration
│   ├── Models/             # Entity models (7 entities)
│   ├── DTOs/               # Data Transfer Objects (19 DTOs)
│   ├── Mapping/            # Entity ↔ DTO mappers (6 mappers)
│   ├── Constants/          # Error messages and constants (2 files)
│   ├── Migrations/         # EF Core database migrations (3 files)
│   ├── Properties/         # Launch settings
│   └── Program.cs          # Application startup configuration
│
└── ClinicAPI.Tests/        # Test project
    ├── MapperTests.cs      # DTO mapping tests (9 tests)
    └── ValidationServiceTests.cs  # Validation tests (10 tests)
```

---
