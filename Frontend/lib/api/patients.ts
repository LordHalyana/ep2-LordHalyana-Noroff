import { apiGet, apiPost } from '../api';
import { Patient, PatientRequest } from '../types';

/**
 * Lookup an existing patient by name and date of birth
 * @param data - Patient lookup criteria
 */
export async function lookupPatient(data: {
  firstName: string;
  lastName: string;
  dateOfBirth: string;
}): Promise<Patient> {
  const params = new URLSearchParams({
    firstName: data.firstName,
    lastName: data.lastName,
    dateOfBirth: data.dateOfBirth,
  });
  
  return apiGet<Patient>(`/patients/lookup?${params.toString()}`);
}

/**
 * Create a new patient
 * @param data - Patient information
 */
export async function createPatient(data: PatientRequest): Promise<Patient> {
  return apiPost<Patient>('/patients', data);
}
