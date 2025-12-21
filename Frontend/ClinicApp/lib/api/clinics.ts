import { apiGet } from '../api';
import { Clinic } from '../types';

/**
 * Get all clinics
 */
export async function getClinics(): Promise<Clinic[]> {
  return apiGet<Clinic[]>('/clinics');
}

/**
 * Get a single clinic by ID
 */
export async function getClinic(id: number): Promise<Clinic> {
  return apiGet<Clinic>(`/clinics/${id}`);
}
