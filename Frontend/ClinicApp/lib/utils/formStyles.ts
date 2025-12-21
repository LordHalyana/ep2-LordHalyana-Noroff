// Centralized form styling utils

export const formStyles = {
  // Label styling
  label: "block text-sm font-medium text-gray-300 mb-1",
  
  // Input field styling (text, date, email, etc.)
  input: "w-full px-3 py-2 bg-dark-input border-2 border-dark-border-light rounded-md shadow-sm text-white placeholder-gray-500 focus:outline-none focus:ring-2 focus:ring-blue-500 focus:border-blue-500 transition-all duration-200",
  
  // Input field with error state
  inputError: "w-full px-3 py-2 bg-dark-input border-2 border-red-500 rounded-md shadow-sm text-white placeholder-gray-500 focus:outline-none focus:ring-2 focus:ring-red-500 focus:border-red-500 transition-all duration-200",
  
  // Select/dropdown styling
  select: "w-full px-3 py-2 bg-dark-input border-2 border-dark-border-light rounded-md text-white focus:outline-none focus:ring-2 focus:ring-blue-500 focus:border-blue-500 shadow-sm",
  
  // Select/dropdown with error state
  selectError: "w-full px-3 py-2 bg-dark-input border-2 border-red-500 rounded-md text-white focus:outline-none focus:ring-2 focus:ring-red-500 focus:border-red-500 shadow-sm",
  
  // Error message text
  errorText: "text-red-400 text-sm mt-1",
} as const;
