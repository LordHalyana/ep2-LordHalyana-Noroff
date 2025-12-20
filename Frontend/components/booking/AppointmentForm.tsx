'use client';

import { useState, useEffect } from 'react';
import PatientInfoFields from './PatientInfoFields';
import FormSelect from '../ui/FormSelect';
import DateTimePicker from './DateTimePicker';
import DurationSelector from './DurationSelector';
import LoadingSpinner from '../ui/LoadingSpinner';
import Card from '../ui/Card';
import { Doctor, Category, Clinic } from '@/lib/types';
import { validateEmail, validateDateOfBirth, validateFutureDate, validateRequired } from '@/lib/utils/validation';

interface AppointmentFormProps {
  onSubmit: (formData: FormData) => Promise<void>;
  doctors: Doctor[];
  categories: Category[];
  clinics: Clinic[];
  loadingDoctors: boolean;
  loadingCategories: boolean;
  loadingClinics: boolean;
  errorDoctors?: string | null;
  errorCategories?: string | null;
  errorClinics?: string | null;
  initialDoctorId?: number | null;
}

export interface FormData {
  // Patient info
  firstName: string;
  lastName: string;
  dateOfBirth: string;
  email?: string;
  // Appointment details
  doctorId: number | null;
  categoryId: number | null;
  clinicId: number | null;
  appointmentDate: string;
  durationMinutes: number;
}

export default function AppointmentForm({
  onSubmit,
  doctors,
  categories,
  clinics,
  loadingDoctors,
  loadingCategories,
  loadingClinics,
  errorDoctors,
  errorCategories,
  errorClinics,
  initialDoctorId,
}: AppointmentFormProps) {
  const [formData, setFormData] = useState<FormData>({
    firstName: '',
    lastName: '',
    dateOfBirth: '',
    email: '',
    doctorId: initialDoctorId || null,
    categoryId: null,
    clinicId: null,
    appointmentDate: '',
    durationMinutes: 0,
  });

  const [errors, setErrors] = useState<Record<string, string>>({});
  const [submitting, setSubmitting] = useState(false);

  // Pre-select clinic when initial doctor is set
  useEffect(() => {
    if (initialDoctorId && doctors.length > 0) {
      const selectedDoctor = doctors.find(d => d.id === initialDoctorId);
      if (selectedDoctor) {
        setFormData(prev => ({
          ...prev,
          doctorId: initialDoctorId,
          clinicId: selectedDoctor.clinicId,
        }));
      }
    }
  }, [initialDoctorId, doctors]);

  // Filter doctors based on selected clinic
  const doctorsAtClinic = doctors.filter(
    (doc) => !formData.clinicId || doc.clinicId === formData.clinicId
  );

  const updateField = (field: keyof FormData, value: string | number) => {
    setFormData((prev) => {
      const updated = { ...prev, [field]: value };
      
      // If clinic changes, clear doctor selection
      if (field === 'clinicId') {
        updated.doctorId = null;
      }
      
      return updated;
    });
    
    // Clear the error
    if (errors[field]) {
      setErrors((prev) => {
        const newErrors = { ...prev };
        delete newErrors[field];
        return newErrors;
      });
    }
    
    // Clear error when clinicId changes
    if (field === 'clinicId' && errors.doctorId) {
      setErrors((prev) => {
        const newErrors = { ...prev };
        delete newErrors.doctorId;
        return newErrors;
      });
    }
  };

  const validateForm = (): boolean => {
    const newErrors: Record<string, string> = {};

    const firstNameError = validateRequired(formData.firstName, 'First name');
    if (firstNameError) newErrors.firstName = firstNameError;

    const lastNameError = validateRequired(formData.lastName, 'Last name');
    if (lastNameError) newErrors.lastName = lastNameError;

    const dobError = validateDateOfBirth(formData.dateOfBirth);
    if (dobError) {
      newErrors.dateOfBirth = dobError;
    }
    const emailError = validateEmail(formData.email);
    if (emailError) {
      newErrors.email = emailError;
    }
    if (!formData.doctorId) {
      newErrors.doctorId = 'Please select a doctor';
    }
    if (!formData.categoryId) {
      newErrors.categoryId = 'Please select a category';
    }
    if (!formData.clinicId) {
      newErrors.clinicId = 'Please select a clinic';
    }
    const dateError = validateFutureDate(formData.appointmentDate);
    if (dateError) {
      newErrors.appointmentDate = dateError;
    }
    if (!formData.durationMinutes || formData.durationMinutes <= 0) {
      newErrors.durationMinutes = 'Please select a duration';
    }

    setErrors(newErrors);
    return Object.keys(newErrors).length === 0;
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    
    if (!validateForm()) {
      return;
    }

    setSubmitting(true);

    try {
      await onSubmit(formData);
      
      // Reset form after successful submission
      setFormData({
        firstName: '',
        lastName: '',
        dateOfBirth: '',
        email: '',
        doctorId: null,
        categoryId: null,
        clinicId: null,
        appointmentDate: '',
        durationMinutes: 0,
      });
    } finally {
      setSubmitting(false);
    }
  };

  return (
    <form onSubmit={handleSubmit} className="max-w-3xl mx-auto">
      <Card className="p-8">
        {/* Page Title */}
        <div className="text-center mb-10">
          <h1 className="text-4xl md:text-5xl font-bold text-white">
            Book an Appointment
          </h1>
        </div>

        <fieldset disabled={submitting} className="space-y-8">
          {/* Patient Information Section */}
          <PatientInfoFields
            firstName={formData.firstName}
            lastName={formData.lastName}
            dateOfBirth={formData.dateOfBirth}
            email={formData.email}
            onChange={(field, value) => updateField(field as keyof FormData, value)}
            errors={errors}
          />

          {/* Appointment Details Section */}
          <div className="space-y-6">
        <h3 className="text-xl font-bold text-white mb-6 pb-3 border-b border-dark-border">Appointment Details</h3>

        <FormSelect
          id="clinic"
          label="Select Clinic"
          options={clinics}
          selectedValue={formData.clinicId}
          onChange={(id) => updateField('clinicId', id)}
          loading={loadingClinics}
          error={errorClinics}
          placeholder="-- Choose a clinic --"
          loadingMessage="Loading clinics..."
          errorMessage="Error loading clinics"
          renderOption={(clinic) => 
            clinic.address 
              ? `${clinic.name} - ${clinic.address}` 
              : clinic.name
          }
          required
        />

        <FormSelect
          id="doctor"
          label="Select Doctor"
          options={doctorsAtClinic}
          selectedValue={formData.doctorId}
          onChange={(id) => updateField('doctorId', id)}
          loading={loadingDoctors}
          error={errorDoctors}
          disabled={!formData.clinicId || doctorsAtClinic.length === 0}
          loadingMessage="Loading doctors..."
          errorMessage={`Error loading doctors${errorDoctors ? `: ${errorDoctors}` : ''}`}
          getDisabledMessage={() => {
            return !formData.clinicId 
              ? '-- Select a clinic first --'
              : doctorsAtClinic.length === 0
              ? '-- No doctors available at this clinic --'
              : '-- Choose a doctor --';
          }}
          helperText={
            formData.clinicId 
              ? `${doctorsAtClinic.length} doctor${doctorsAtClinic.length !== 1 ? 's' : ''} available at this clinic`
              : 'Please select a clinic to see available doctors'
          }
          renderOption={(doctor) => 
            `Dr. ${doctor.firstName} ${doctor.lastName}${doctor.specialityName ? ` - ${doctor.specialityName}` : ''}`
          }
          required
        />

        <FormSelect
          id="category"
          label="Appointment Category"
          options={categories}
          selectedValue={formData.categoryId}
          onChange={(id) => updateField('categoryId', id)}
          loading={loadingCategories}
          error={errorCategories}
          placeholder="-- Choose a category --"
          loadingMessage="Loading categories..."
          errorMessage="Error loading categories"
          renderOption={(category) => category.name}
          required
        />

        <DurationSelector
          duration={formData.durationMinutes}
          onChange={(duration) => updateField('durationMinutes', duration)}
          error={errors.durationMinutes}
        />

        <DateTimePicker
          appointmentDate={formData.appointmentDate}
          onChange={(date) => updateField('appointmentDate', date)}
          error={errors.appointmentDate}
          doctorId={formData.doctorId}
          duration={formData.durationMinutes}
        />
          </div>

          {/* Submit Button */}
          <div className="flex justify-center pt-4">
            <button
              type="submit"
              disabled={submitting || loadingDoctors || loadingCategories || loadingClinics}
              className={`
                px-8 py-3 rounded-md font-medium text-white transform
                transition-all duration-200
                ${
                  submitting || loadingDoctors || loadingCategories || loadingClinics
                    ? 'bg-gray-700 cursor-not-allowed'
                    : 'bg-blue-600 hover:bg-blue-700 hover:shadow-lg hover:scale-105 focus:ring-2 focus:ring-blue-500 focus:outline-none'
                }
              `}
            >
              {submitting ? (
                <span className="flex items-center gap-2">
                  <LoadingSpinner size="sm" />
                  Booking Appointment...
                </span>
              ) : (
                'Book Appointment'
              )}
            </button>
          </div>
        </fieldset>
      </Card>
    </form>
  );
}
