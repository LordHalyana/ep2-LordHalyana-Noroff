import { ApiException } from '@/lib/api';

// Extracts a user-friendly error message from any error type
export function getErrorMessage(error: unknown, fallback?: string): string {
  // Check for API-specific exceptions first
  if (error instanceof ApiException) {
    return error.message;
  }
  
  // Check for standard JavaScript errors
  if (error instanceof Error) {
    return error.message;
  }
  
  // Fallback for unknown error types
  return fallback || 'An unexpected error occurred';
}
