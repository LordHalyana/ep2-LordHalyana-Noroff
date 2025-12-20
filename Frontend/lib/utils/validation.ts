export function validateEmail(email: string | undefined): string | undefined {
  if (!email || email.trim() === '') {
    return undefined;
  }

  // Simple email format check
  const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
  
  if (!emailRegex.test(email)) {
    return "Invalid email format";
  }

  return undefined;
}

// Validates date of birth (required field)
export function validateDateOfBirth(dob: string | undefined): string | undefined {
  if (!dob || dob.trim() === '') {
    return 'Date of birth is required';
  }

  const birthDate = new Date(dob);
  const today = new Date();
  
  // Check if valid date
  if (isNaN(birthDate.getTime())) {
    return 'Invalid date format';
  }
  
  // Check if date is in the future
  if (birthDate > today) {
    return 'Date of birth cannot be in the future';
  }

  return undefined;
}

// Validates appointment date is in future (required field)
export function validateFutureDate(date: string | undefined): string | undefined {
  if (!date || date.trim() === '') {
    return 'Appointment date and time is required';
  }

  const appointmentDate = new Date(date);
  const now = new Date();
  
  // Check if valid date
  if (isNaN(appointmentDate.getTime())) {
    return 'Invalid date format';
  }
  
  // Must be in future
  if (appointmentDate <= now) {
    return 'Appointment date must be in the future';
  }

  return undefined;
}

// Validates required text field
export function validateRequired(value: string | undefined, fieldName: string): string | undefined {
  if (!value || value.trim() === '') {
    return `${fieldName} is required`;
  }
  return undefined;
}
