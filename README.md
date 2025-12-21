[![Review Assignment Due Date](https://classroom.github.com/assets/deadline-readme-button-22041afd0340ce965d47ae6ef1cefeee28c7c493a6346c4f15d667ab976d596c.svg)](https://classroom.github.com/a/VZZzD4AS)

![](http://images.restapi.co.za/pvt/Noroff-64.png)

# Noroff

# Back-end Development Year 2

# Exam Project 2 - Clinic Appointment Booking System

A full-stack web application for managing medical clinic appointments, built with ASP.NET Core 9.0 (Backend) and Next.js 16 (Frontend).

## 📋 Project Overview

This application enables patients to book medical appointments with doctors across multiple clinic locations. The system includes real-time search, conflict detection, and comprehensive CRUD operations for all entities.

**Key Features:**

- 🔍 Real-time doctor search with debouncing
- 📅 Appointment booking with time conflict prevention
- 🏥 Multi-clinic and multi-speciality support
- 📱 Responsive design with Tailwind CSS
- 🌓 Dark theme UI
- ✅ Comprehensive validation and error handling

---

## 🖥️ Backend (ASP.NET Core)

**Technology Stack:** ASP.NET Core 9.0, Entity Framework Core, MySQL

**Description:** REST API with Swagger documentation, built using Code-First approach with EF Core migrations. Includes appointment conflict detection, duplicate email validation, and dependency checking.

**Features:**

- 6 REST API controllers (Appointments, Doctors, Patients, Clinics, Categories, Specialities)
- Business logic layer with appointment conflict detection
- Code-First database migrations with seed data
- 19 automated tests (xUnit + InMemory database)
- Swagger documentation at `/doc`

**Prerequisites:**

- .NET 9.0 SDK
- MySQL Server
- Visual Studio 2022, Rider, or VS Code

**Quick Start:**

```bash
# From repository root
cd Backend/ClinicAPI

# Update connection string in appsettings.json
# Then run:
dotnet run

# Access Swagger: http://localhost:5049/doc
```

📖 **[Full Backend Documentation](Backend/Readme.md)**

---

## 🌐 Frontend (Next.js)

**Technology Stack:** Next.js 16, React 19, TypeScript 5, Tailwind CSS 4

**Description:** Server-side rendered React application with real-time search, form validation, and responsive UI. Uses API proxy for CORS handling and debounced search for optimal performance.

**Features:**

- Home page with appointment booking form
- Real-time doctor search (500ms debounce, 2-char minimum)
- Multi-step appointment booking with validation
- 12 reusable components (4 feature, 6 UI, 2 layout)
- Custom hooks for API data fetching
- Centralized error handling and validation

**Prerequisites:**

- Node.js 18+ installed
- npm, yarn, pnpm, or bun package manager
- Backend API running (default: http://localhost:5049)

**Quick Start:**

```bash
# From repository root
cd Frontend/ClinicApp

# Install dependencies
npm install

# Create .env.local with:
# NEXT_PUBLIC_API_BASE_URL=http://localhost:5049/api

# Start development server
npm run dev

# Open browser: http://localhost:3000
```

📖 **[Full Frontend Documentation](Frontend/Readme.md)**

---

## 🚀 Running Both Applications

### Option 1: Manual Start

**Terminal 1 (Backend):**

```bash
cd Backend/ClinicAPI
dotnet run
```

**Terminal 2 (Frontend):**

```bash
cd Frontend/ClinicApp
npm run dev
```

### Option 2: From Solution (Backend Only)

```bash
# From repository root
start jan25ft-ep2-LordHalyana.sln
# Then press F5 in Visual Studio
```

Then start frontend separately in Terminal 2.

**Access Points:**

- Frontend: http://localhost:3000
- Backend API: http://localhost:5049
- Swagger Docs: http://localhost:5049/doc

---

## 📡 ENDPOINTS

<details>
<summary><b>Backend API Endpoints</b></summary>

### Appointments

- `GET` `/api/Appointments` - Get all appointments
- `GET` `/api/Appointments/{id}` - Get appointment by ID
- `POST` `/api/Appointments` - Create appointment
- `PUT` `/api/Appointments/{id}` - Update appointment
- `DELETE` `/api/Appointments/{id}` - Delete appointment
- `GET` `/api/Appointments/unavailable-slots?doctorId={id}&date={date}` - Get unavailable slots

### Doctors

- `GET` `/api/Doctors` - Get all doctors
- `GET` `/api/Doctors/{id}` - Get doctor by ID
- `GET` `/api/Doctors/search?name={name}` - Search doctors
- `POST` `/api/Doctors` - Create doctor
- `PUT` `/api/Doctors/{id}` - Update doctor
- `DELETE` `/api/Doctors/{id}` - Delete doctor

### Patients

- `GET` `/api/Patients` - Get all patients
- `GET` `/api/Patients/{id}` - Get patient by ID
- `GET` `/api/Patients/lookup?firstName={fn}&lastName={ln}&dateOfBirth={dob}` - Lookup patient
- `POST` `/api/Patients` - Create patient
- `PUT` `/api/Patients/{id}` - Update patient
- `DELETE` `/api/Patients/{id}` - Delete patient

### Clinics

- `GET` `/api/Clinics` - Get all clinics
- `GET` `/api/Clinics/{id}` - Get clinic by ID
- `POST` `/api/Clinics` - Create clinic
- `PUT` `/api/Clinics/{id}` - Update clinic
- `DELETE` `/api/Clinics/{id}` - Delete clinic

### Categories

- `GET` `/api/Categories` - Get all categories
- `GET` `/api/Categories/{id}` - Get category by ID
- `POST` `/api/Categories` - Create category
- `PUT` `/api/Categories/{id}` - Update category
- `DELETE` `/api/Categories/{id}` - Delete category

### Specialities

- `GET` `/api/Specialities` - Get all specialities
- `GET` `/api/Specialities/{id}` - Get speciality by ID
- `POST` `/api/Specialities` - Create speciality
- `PUT` `/api/Specialities/{id}` - Update speciality
- `DELETE` `/api/Specialities/{id}` - Delete speciality

**📖 [Full API Documentation with Request/Response Examples](Backend/Readme.md#endpoints)**

</details>

<details>
<summary><b>Frontend Pages</b></summary>

### Application Routes

- `GET` `/` - Home page (appointment booking form)
- `GET` `/search` - Doctor search page (real-time search)

**📖 [Full Frontend Documentation](Frontend/Readme.md)**

</details>

---

## 📚 REFERENCES

### Code Assistance

**GitHub Copilot** was used throughout both backend and frontend development for:

- Code completion, refactoring, and documentation (85 files total: 54 backend, 31 frontend)
- In-depth code analysis and quality reviews

**Common Copilot Analysis Prompt:**

The following prompt was used extensively for in-depth code analysis across the project:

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

This prompt helped ensure code quality while avoiding overengineering.

---

<details>
<summary><b>Backend References</b></summary>

### Learning Resources

- **Microsoft ASP.NET Core Documentation**: https://learn.microsoft.com/en-us/aspnet/core/
- **Entity Framework Core Documentation**: https://learn.microsoft.com/en-us/ef/core/
- **Microsoft C# Documentation**: https://learn.microsoft.com/en-us/dotnet/csharp/

### Third-Party Libraries

- `Microsoft.EntityFrameworkCore` (9.0.0)
- `Pomelo.EntityFrameworkCore.MySql` (9.0.0)
- `Swashbuckle.AspNetCore` (7.2.0) - Swagger/OpenAPI

**📖 [Full Backend References](Backend/Readme.md#references)**

</details>

<details>
<summary><b>Frontend References</b></summary>

### Learning Resources

- **Next.js Documentation**: https://nextjs.org/docs
- **React Documentation**: https://react.dev
- **TypeScript Documentation**: https://www.typescriptlang.org/docs
- **Tailwind CSS Documentation**: https://tailwindcss.com/docs

### Third-Party Libraries

- `next` (16.0.5) - React framework with App Router
- `react` (19.2.0) - UI library
- `tailwindcss` (^4) - Utility-first CSS framework

**📖 [Full Frontend References](Frontend/Readme.md#references)**

</details>

---

## ℹ️ Course Information

Instruction for the course assignment is in the LMS (Moodle) system of Noroff.  
[https://lms.noroff.no](https://lms.noroff.no)

![](http://images.restapi.co.za/pvt/ca_important.png)

You will not be able to make any submissions after the course assignment deadline. Make sure to make all your commit **BEFORE** the deadline to this repository.

![](http://images.restapi.co.za/pvt/help.png)

If you need help with any instructions for the course assignment, contact your teacher on **Microsoft Teams**.

**REMEMBER** Your Moodle LMS submission must have your repository link **AND** your Github username in the text file.

---

## 🎓 Acknowledgments

This project was completed as **individual work** for Noroff EP2.

No code was directly copied from other students or external sources beyond what is documented in the references sections.
