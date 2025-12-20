import { formStyles } from '@/lib/utils/formStyles';
import ErrorText from '@/components/ui/ErrorText';

interface DurationSelectorProps {
  duration: number;
  onChange: (duration: number) => void;
  error?: string;
}

export default function DurationSelector({
  duration,
  onChange,
  error,
}: DurationSelectorProps) {
  const durationOptions = [15, 30, 45, 60, 90, 120];

  return (
    <div className="space-y-2">
      <label htmlFor="duration" className={formStyles.label}>
        Appointment Duration <span className="text-red-400">*</span>
      </label>
      <select
        id="duration"
        value={duration}
        onChange={(e) => onChange(Number(e.target.value))}
        className={error ? formStyles.selectError : formStyles.select}
        required
      >
        <option value="">-- Select duration --</option>
        {durationOptions.map((minutes) => (
          <option key={minutes} value={minutes}>
            {minutes} minutes ({minutes / 60 < 1 ? `${minutes} min` : `${minutes / 60} hour${minutes / 60 > 1 ? 's' : ''}`})
          </option>
        ))}
      </select>
      <ErrorText message={error} />
    </div>
  );
}
