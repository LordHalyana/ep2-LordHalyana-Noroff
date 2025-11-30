# Clinic Appointment Booking System

---

## 📋 Important Information

**Grading:** This Exam Project is graded as a whole, meaning that front-end and back-end must be submitted to obtain a grade.

> **⚠️ NOTE:** Due to the application's execution on a local host, a CORS error may occur when attempting to run both the front-end and back-end on different ports. The following Documentation can be used to investigate and the cause of this error and configure your project accordingly: https://learn.microsoft.com/en-us/aspnet/core/security/?view=aspnetcore-8.0

---

## 🎯 Scenario

A group of medical clinics has decided to offer patients an online Appointment Booking system. They have approached you to develop this system.

It must take the form of a full-stack web application (Front-end, Back-end, Database) that allows patients to book a doctor's appointment **without registering or logging in** to the system.

---

## 🛠️ Technology Stack

| Component               | Required Technology                |
| ----------------------- | ---------------------------------- |
| **Database**            | MySQL                              |
| **REST API back-end**   | ASP.NET Core with Entity Framework |
| **Front-end interface** | React                              |
| **API Documentation**   | Swagger                            |

---

## 🗄️ Database Requirements

### General Requirements

- A MySQL Database must be created and used for this application
- The database must be designed in **3rd normal form**
- A **Code-First** development approach should be used to create the database
- The tables must include relevant columns and data types
- All relevant relationships between tables must also be created
- The initial database creation, all database operations and queries must be performed using **Entity Framework**

### Entity Relationships

- Each **doctor** has a **Speciality** (Some have the same Speciality)
- A **patient** can have more than one **appointment**
- Each **appointment** has:
  - One **category**
  - One specific **clinic**
- A **clinic** can have more than one **doctor**
- Each **doctor** has a specific **speciality**
- Remember to account for many doctors having the same speciality

---

## 🔧 Back-end Requirements

### General Requirements

- An **ASP.NET Core REST API** must be created as the back-end of this application
- **Entity Framework** must be used as the ORM
- REST API endpoints must be created to facilitate **CRUD operations** for all tables in the database
- All endpoints must return the correct results as **JSON objects**
- **Validation** must exist to prevent duplicate data records being added to the database
- **Validation** must exist to check for existing dependencies before deletion of database records
- If you require more endpoints in your back-end, they can be added to the project (Remember to specify these in your README file too)

### 👤 Patients

Any patient should be able to use the system **without authentication** (i.e., no registration or login required). However, when a patient creates an appointment, some patient information must be stored in the database.

**Examples of Patient Data commonly captured:**

- First name
- Last name
- Email
- Social Security Number
- Birthdate
- Gender
- Tax Number
- Religion
- Email address
- Driver's License Number
- Medical Insurance Member Number

> **⚠️ IMPORTANT:** For this Clinic Appointment Booking System, ensure that only the **Non-Sensitive PII** from this list is stored in the database.

### 📅 Appointments

When creating an Appointment, validation should exist to ensure that a **clashing appointment is not created**.

**Example:** A patient at a clinic cannot book 2 appointments at the same time.

### 🔍 Search

Create a single API endpoint allowing users to search for a doctor's first name or last name. This search should return a JSON object as a result, containing:

- The doctor's full name
- The name of the clinic where the doctor is assigned
- The name of the doctor's speciality

**Note:** LINQ or raw SQL can be used for the database query in this endpoint. Ensure that adequate validation has been implemented for this endpoint.

---

## 💻 Front-end Requirements

Your Exam Project must include a separate Front-end Interface. The front-end system must **only use API endpoints created in the back-end**.

### General Requirements

- ⏳ The application should have simple **loading element** that is displayed to the user while it processes network requests to the server
- 🎨 The application should contain a simple **header** containing a navigation bar, as well as a **footer** with the current year displayed on all pages
- 🚫 The application does **not** require a login screen
- 🏠 The appointment booking page should be the first page that is displayed at the root (`/`) of the application
- 🎭 UI component libraries may optionally be used to enhance the look and feel of the application
- 🎯 Attention should be given to user experience and functionality when designing the front-end

### 📝 Appointment Booking Page

A patient should be able to book an appointment.

**Required Information:**

- **Patient information:**
  - First name
  - Last name
  - Date of birth
- **Appointment details:**
  - Doctor chosen (from a dynamically loaded Select element with options from the database)
  - Appointment date
  - Appointment duration (in minutes)

**Validation:**

- Appropriate error messages should be displayed to the user if the appointment form is invalid
- Error message if the date and time chosen for the appointment is already booked by another patient

### 🔍 Search Page

A search page where a doctor's first or last name can be entered and a list of details can be populated:

- Full name
- Clinic name
- Doctor's speciality

**Validation:**

- If the doctor could not be found, an appropriate message should be displayed to the user

### 🛣️ Routes

The application should have routes for the above functionality:

- `/` or `/book` - Appointment booking page
- `/search` - Doctor search page

---

## 📚 Documentation Requirements

### API Documentation (Swagger)

- The API documentation (Swagger) must include **methods** and **JSON objects**
- It must be accessible from the endpoint `/doc` from the API URL
- **Example:** `http://localhost:3000/doc`

### README File

#### Required Sections:

**1. ENDPOINTS**

- A description of each endpoint must be specified in the README file
- This must be indicated in the project's README file under the heading **"ENDPOINTS"**

**2. REFERENCES**
Students must indicate where they have received help or used outside knowledge for their Exam Project. This must be indicated in the project's README file under the heading **"REFERENCES"**.

This would include:

- Acknowledgments of any help received from other students (If the student is working in a mentor group)
- Any code or knowledge that has been sourced from internet forums, textbooks, AI-generated code, etc.

> **⚠️ NOTE:** Each project is checked for plagiarism using various tools and software. Therefore, this step is **VERY IMPORTANT**.

---
