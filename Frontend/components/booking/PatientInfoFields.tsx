import { formStyles } from '@/lib/utils/formStyles';
import ErrorText from '@/components/ui/ErrorText';

interface PatientInfoFieldsProps {
  firstName: string;
  lastName: string;
  dateOfBirth: string;
  email?: string;
  onChange: (field: string, value: string | number) => void;
  errors?: {
    firstName?: string;
    lastName?: string;
    dateOfBirth?: string;
    email?: string;
  };
}

export default function PatientInfoFields({
  firstName,
  lastName,
  dateOfBirth,
  email,
  onChange,
  errors = {},
}: PatientInfoFieldsProps) {
  return (
    <div className="space-y-4">
      <h3 className="text-xl font-bold text-white mb-6 pb-3 border-b border-dark-border">Patient Information</h3>
      
      <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
        {/* First Name */}
        <div>
          <label htmlFor="firstName" className={formStyles.label}>
            First Name <span className="text-red-400">*</span>
          </label>
          <input
            type="text"
            id="firstName"
            value={firstName}
            onChange={(e) => onChange('firstName', e.target.value)}
            onBlur={(e) => onChange('firstName', e.target.value.trim())}
            className={errors.firstName ? formStyles.inputError : formStyles.input}
            placeholder="Enter first name"
            required
          />
          <ErrorText message={errors.firstName} />
        </div>

        {/* Last Name */}
        <div>
          <label htmlFor="lastName" className={formStyles.label}>
            Last Name <span className="text-red-400">*</span>
          </label>
          <input
            type="text"
            id="lastName"
            value={lastName}
            onChange={(e) => onChange('lastName', e.target.value)}
            onBlur={(e) => onChange('lastName', e.target.value.trim())}
            className={errors.lastName ? formStyles.inputError : formStyles.input}
            placeholder="Enter last name"
            required
          />
          <ErrorText message={errors.lastName} />
        </div>
      </div>

      {/* Date of Birth and Email */}
      <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
        {/* Date of Birth */}
        <div>
          <label htmlFor="dateOfBirth" className={formStyles.label}>
            Date of Birth <span className="text-red-400">*</span>
          </label>
          <input
            type="date"
            id="dateOfBirth"
            value={dateOfBirth}
            onChange={(e) => onChange('dateOfBirth', e.target.value)}
            className={errors.dateOfBirth ? formStyles.inputError : formStyles.input}
            max={new Date().toISOString().split('T')[0]}
            placeholder="YYYY-MM-DD"
            required
          />
          <ErrorText message={errors.dateOfBirth} />
        </div>

        {/* Email (Optional) */}
        <div>
          <label htmlFor="email" className={formStyles.label}>
            Email (Optional)
          </label>
          <input
            type="email"
            id="email"
            value={email || ''}
            onChange={(e) => onChange('email', e.target.value)}
            onBlur={(e) => onChange('email', e.target.value.trim())}
            className={errors.email ? formStyles.inputError : formStyles.input}
            placeholder="email@example.com"
          />
          <ErrorText message={errors.email} />
        </div>
      </div>
    </div>
  );
}
