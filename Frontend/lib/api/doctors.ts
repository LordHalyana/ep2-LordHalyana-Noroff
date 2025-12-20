import { apiGet, apiPost } from '../api';
import { Doctor, DoctorSearchResult } from '../types';

/**
 * Get all doctors for dropdown selection
 */
export async function getDoctors(): Promise<Doctor[]> {
  return apiGet<Doctor[]>('/doctors');
}

/**
 * Search for doctors by name (first or last name)
 * @param query - Search query (doctor's first or last name)
 */
export async function searchDoctors(query: string): Promise<DoctorSearchResult[]> {
  return apiGet<DoctorSearchResult[]>(`/doctors/search?name=${encodeURIComponent(query)}`);
}
