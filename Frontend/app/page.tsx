'use client';

import { useEffect } from 'react';
import { useSearchParams } from 'next/navigation';
import AppointmentForm, { FormData } from '@/components/booking/AppointmentForm';
import LoadingSpinner from '@/components/ui/LoadingSpinner';
import { useApi } from '@/lib/hooks/useApi';
import { getDoctors } from '@/lib/api/doctors';
import { getCategories } from '@/lib/api/categories';
import { getClinics } from '@/lib/api/clinics';
import { createPatient, lookupPatient } from '@/lib/api/patients';
import { createAppointment as createAppointmentAPI } from '@/lib/api/appointments';
import { Doctor, Category, Clinic } from '@/lib/types';
import { useToast } from '@/components/ui/Toast';
import { TOAST_DURATION } from '@/lib/constants/app';
import { getErrorMessage } from '@/lib/utils/errors';

export default function Home() {
  const searchParams = useSearchParams();
  const { data: doctors, loading: loadingDoctors, error: errorDoctors } = useApi<Doctor[]>(getDoctors, true);
  const { data: categories, loading: loadingCategories, error: errorCategories } = useApi<Category[]>(getCategories, true);
  const { data: clinics, loading: loadingClinics, error: errorClinics } = useApi<Clinic[]>(getClinics, true);
  const { showToast } = useToast();

  const handleSubmit = async (formData: FormData): Promise<void> => {
    if (!formData.doctorId || !formData.categoryId || !formData.clinicId) {
      showToast('Please complete all required fields', 'error', TOAST_DURATION.INFO);
      return;
    }

    try {
      // Look up existing patient or create a new one
      let patientId: number;
      
      try {
        const existingPatient = await lookupPatient({
          firstName: formData.firstName,
          lastName: formData.lastName,
          dateOfBirth: formData.dateOfBirth,
        });
        
        patientId = existingPatient.id;
        
      } catch {
        // Patient not found - create new one
        const patientData = {
          firstName: formData.firstName,
          lastName: formData.lastName,
          dateOfBirth: formData.dateOfBirth,
          ...(formData.email && { email: formData.email }),
        };
        
        const newPatient = await createPatient(patientData);
        patientId = newPatient.id;
      }

      const appointmentDateTime = new Date(formData.appointmentDate).toISOString();
      
      // Backend expects PascalCase property names for C# API
      const appointment = {
        PatientId: patientId,
        DoctorId: formData.doctorId,
        CategoryId: formData.categoryId,
        ClinicId: formData.clinicId,
        AppointmentDate: appointmentDateTime,
        DurationMinutes: formData.durationMinutes,
      };

      await createAppointmentAPI(appointment);
      
      const appointmentDate = new Date(formData.appointmentDate).toLocaleDateString();
      showToast(
        `Appointment booked for ${formData.firstName} ${formData.lastName} on ${appointmentDate}`,
        'success',
        TOAST_DURATION.SUCCESS
      );
    } catch (error) {
      showToast(
        getErrorMessage(error, 'Unable to book appointment. The selected time slot may no longer be available.'),
        'error',
        TOAST_DURATION.ERROR
      );
    }
  };

  const loadingInitialData = (loadingDoctors || loadingCategories || loadingClinics) && !doctors && !categories && !clinics;

  // Get initial doctor ID from URL if present
  const initialDoctorId = searchParams.get('doctorId');

  return (
    <div className="py-8 min-h-screen">
      <div className="max-w-4xl mx-auto px-4">
        {loadingInitialData ? (
          <div className="flex justify-center py-12">
            <LoadingSpinner size="lg" />
          </div>
        ) : (
          <AppointmentForm
            onSubmit={handleSubmit}
            doctors={doctors || []}
            categories={categories || []}
            clinics={clinics || []}
            loadingDoctors={loadingDoctors}
            loadingCategories={loadingCategories}
            loadingClinics={loadingClinics}
            errorDoctors={errorDoctors}
            errorCategories={errorCategories}
            errorClinics={errorClinics}
            initialDoctorId={initialDoctorId ? Number(initialDoctorId) : null}
          />
        )}
      </div>
    </div>
  );
}
