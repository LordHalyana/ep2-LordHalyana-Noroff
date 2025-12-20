interface FormSelectOption {
  id: number;
}

interface FormSelectProps<T extends FormSelectOption> {
  // Identity
  id: string;
  label: string;
  
  // Data
  options: T[];
  selectedValue: number | null;
  onChange: (value: number) => void;
  
  // State
  loading?: boolean;
  error?: string | null;
  disabled?: boolean;
  
  // Customization
  placeholder?: string;
  loadingMessage?: string;
  errorMessage?: string;
  helperText?: string;
  
  // Rendering
  renderOption: (option: T) => string;
  getDisabledMessage?: () => string;
  
  // Validation
  required?: boolean;
}

export default function FormSelect<T extends FormSelectOption>({
  id,
  label,
  options,
  selectedValue,
  onChange,
  loading = false,
  error = null,
  disabled = false,
  placeholder = "-- Choose an option --",
  loadingMessage = "Loading...",
  errorMessage = "Error loading data",
  helperText,
  renderOption,
  getDisabledMessage,
  required = false,
}: FormSelectProps<T>) {
  // Loading state
  if (loading) {
    return (
      <div className="space-y-2">
        <label className="block text-sm font-medium text-gray-300">
          {label} {required && <span className="text-red-400">*</span>}
        </label>
        <div className="w-full px-3 py-2 border-2 border-dark-border-light rounded-md bg-dark-input shadow-sm">
          <p className="text-gray-400">{loadingMessage}</p>
        </div>
      </div>
    );
  }

  // Error state
  if (error) {
    return (
      <div className="space-y-2">
        <label className="block text-sm font-medium text-gray-300">
          {label} {required && <span className="text-red-400">*</span>}
        </label>
        <div className="w-full px-3 py-2 border-2 border-red-500 rounded-md bg-dark-input shadow-sm">
          <p className="text-red-400">{errorMessage}</p>
        </div>
      </div>
    );
  }

  // Normal state
  const placeholderText = disabled && getDisabledMessage 
    ? getDisabledMessage() 
    : placeholder;

  return (
    <div className="space-y-2">
      <label htmlFor={id} className="block text-sm font-medium text-gray-300">
        {label} {required && <span className="text-red-400">*</span>}
      </label>
      <select
        id={id}
        value={selectedValue || ''}
        onChange={(e) => onChange(Number(e.target.value))}
        className="w-full px-3 py-2 bg-dark-input border-2 border-dark-border-light rounded-md text-white focus:outline-none focus:ring-2 focus:ring-blue-500 focus:border-blue-500 shadow-sm disabled:bg-dark-darker disabled:cursor-not-allowed disabled:text-gray-500 disabled:border-dark-border"
        required={required}
        disabled={disabled}
      >
        <option value="">{placeholderText}</option>
        {options.map((option) => (
          <option key={option.id} value={option.id}>
            {renderOption(option)}
          </option>
        ))}
      </select>
      {helperText && (
        <p className="text-sm text-gray-400">{helperText}</p>
      )}
    </div>
  );
}
