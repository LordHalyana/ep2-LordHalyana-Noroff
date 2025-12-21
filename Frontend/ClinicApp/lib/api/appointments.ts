import { apiGet, apiPost } from '../api';
import { Appointment, AppointmentRequest } from '../types';

/**
 * Create a new appointment
 * @param data - Appointment details including patient info
 */
export async function createAppointment(data: AppointmentRequest): Promise<Appointment> {
  return apiPost<Appointment>('/appointments', data);
}

/**
 * Get booked time slots for a doctor on a specific date
 * @param doctorId - The doctor's ID
 * @param date - The date in YYYY-MM-DD format
 */
export async function getBookedSlots(doctorId: number, date: string): Promise<{
  startTime: string;
  endTime: string;
  durationMinutes: number;
}[]> {
  return apiGet<{
    startTime: string;
    endTime: string;
    durationMinutes: number;
  }[]>(`/appointments/unavailable-slots?doctorId=${doctorId}&date=${date}`);
}
