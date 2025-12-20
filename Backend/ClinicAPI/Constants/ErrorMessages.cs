namespace ClinicAPI.Constants;

/// <summary>
/// Centralized error messages for consistent API responses
/// </summary>
public static class ErrorMessages
{
    // Common errors
    public const string IdMismatch = "ID mismatch";

    // Foreign key validation
    public const string InvalidPatientId = "Invalid Patient ID";
    public const string InvalidDoctorId = "Invalid Doctor ID";
    public const string InvalidCategoryId = "Invalid Category ID";
    public const string InvalidClinicId = "Invalid Clinic ID";
    public const string InvalidSpecialityId = "Invalid Speciality ID";

    // Not found errors
    public const string AppointmentNotFound = "Appointment not found";
    public const string PatientNotFound = "Patient not found";
    public const string DoctorNotFound = "Doctor not found";
    public const string CategoryNotFound = "Category not found";
    public const string ClinicNotFound = "Clinic not found";
    public const string SpecialityNotFound = "Speciality not found";

    // Appointment-specific
    public const string AppointmentInPast = "Appointment date must be in the future";
    public const string DoctorTimeSlotBooked = "This time slot is already booked for the selected doctor";
    public const string PatientDoubleBooked = "You already have an appointment at this time";

    // Duplicate validation
    public const string DuplicateDoctorEmail = "A doctor with this email already exists";
    public const string DuplicatePatientEmail = "A patient with this email already exists";
    public const string DuplicateSpecialityName = "A speciality with this name already exists";

    // Deletion dependency errors
    public const string CannotDeleteCategoryWithAppointments = "Cannot delete category with existing appointments";
    public const string CannotDeleteClinicWithDependencies = "Cannot delete clinic with existing doctors or appointments";
    public const string CannotDeleteDoctorWithAppointments = "Cannot delete doctor with existing appointments";
    public const string CannotDeleteSpecialityWithDoctors = "Cannot delete speciality with existing doctors";

    // Search/Query validation
    public const string SearchNameRequired = "Search name parameter is required";
    public const string NoDoctorsFound = "No doctors found with the specified name";
    public const string ValidDoctorIdRequired = "Valid Doctor ID is required";
    public const string DateRequired = "Date is required";
    public const string InvalidDateFormat = "Invalid date format";
    public const string RequiredPatientLookupFields = "First name, last name, and date of birth are required";
    public const string InvalidDateOfBirthFormat = "Invalid date of birth format";

    // Field validation messages
    public const string FirstNameRequired = "First name is required";
    public const string FirstNameLength = "First name must be between 2 and 100 characters";
    public const string LastNameRequired = "Last name is required";
    public const string LastNameLength = "Last name must be between 2 and 100 characters";
    public const string EmailRequired = "Email is required";
    public const string InvalidEmailFormat = "Invalid email format";
    public const string PhoneRequired = "Phone number is required";
    public const string InvalidPhoneFormat = "Invalid phone number format";
    public const string DateOfBirthRequired = "Date of birth is required";
    public const string DateOfBirthInPast = "Date of birth must be in the past";
    public const string SpecialityIdRequired = "Speciality ID is required";
    public const string ClinicIdRequired = "Clinic ID is required";
    public const string PatientIdRequired = "Patient ID is required";
    public const string DoctorIdRequired = "Doctor ID is required";
    public const string CategoryIdRequired = "Category ID is required";
    public const string AppointmentDateRequired = "Appointment date is required";
    public const string DurationRequired = "Duration is required";
    public const string DurationRange = "Duration must be between 15 and 480 minutes";

    // Category validation
    public const string CategoryNameRequired = "Category name is required";
    public const string CategoryNameLength = "Category name must be between 2 and 100 characters";
    public const string CategoryDescriptionLength = "Description cannot exceed 500 characters";

    // Clinic validation
    public const string ClinicNameRequired = "Clinic name is required";
    public const string ClinicNameLength = "Clinic name must be between 2 and 200 characters";
    public const string AddressRequired = "Address is required";
    public const string AddressLength = "Address must be between 5 and 300 characters";

    // Speciality validation
    public const string SpecialityNameRequired = "Speciality name is required";
    public const string SpecialityNameLength = "Speciality name must be between 2 and 100 characters";
}
