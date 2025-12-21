// Patient Types
export interface Patient {
  id: number;
  firstName: string;
  lastName: string;
  dateOfBirth: string;
  email?: string;
}

export interface PatientRequest {
  firstName: string;
  lastName: string;
  dateOfBirth: string;
  email?: string;
}

// Doctor Types
export interface Doctor {
  id: number;
  firstName: string;
  lastName: string;
  email: string;
  phoneNumber: string;
  specialityId: number;
  specialityName: string;
  clinicId: number;
  clinicName: string;
}

export interface DoctorSearchResult {
  id: number;
  fullName: string;
  clinicName: string;
  specialityName: string;
}

// Appointment Types
export interface Appointment {
  id: number;
  patientId: number;
  doctorId: number;
  categoryId: number;
  clinicId: number;
  appointmentDate: string;
  durationMinutes: number;
  patient?: Patient;
  doctor?: Doctor;
  category?: Category;
  clinic?: Clinic;
}

export interface AppointmentRequest {
  PatientId: number;
  DoctorId: number;
  CategoryId: number;
  ClinicId: number;
  AppointmentDate: string;
  DurationMinutes: number;
}

// Category Types
export interface Category {
  id: number;
  name: string;
  description?: string;
}

// Clinic Types
export interface Clinic {
  id: number;
  name: string;
  address?: string;
  phone?: string;
}
