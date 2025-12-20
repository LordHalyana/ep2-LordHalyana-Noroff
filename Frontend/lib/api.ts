// API base from .env
const API_BASE_URL = process.env.NEXT_PUBLIC_API_BASE_URL || 'http://localhost:5127';

// Error class for API
export class ApiException extends Error {
  constructor(
    message: string,
    public statusCode?: number,
    public errors?: Record<string, string[]>
  ) {
    super(message);
    this.name = 'ApiException';
  }
}

// API fetch wrapper with error handling
export async function apiClient<T>(
  endpoint: string,
  options: RequestInit = {}
): Promise<T> {
  const url = `${API_BASE_URL}${endpoint}`;
  
  const config: RequestInit = {
    ...options,
    headers: {
      'Content-Type': 'application/json',
      ...options.headers,
    },
  };

  try {
    const response = await fetch(url, config);
    
    // Handle non-OK responses
    if (!response.ok) {
      let errorMessage = `HTTP ${response.status}: ${response.statusText}`;
      let errors: Record<string, string[]> | undefined;

      try {
        const text = await response.text();
        
        if (text) {
          const errorData = JSON.parse(text);
          errorMessage = errorData.message || errorMessage;
          errors = errorData.errors;
        }
      } catch (e) {
        console.error('Failed to parse error response JSON:', e);
        // If JSON parsing fails, use default error message
      }

      throw new ApiException(errorMessage, response.status, errors);
    }

    // Handle 204 statuscode
    if (response.status === 204) {
      return {} as T;
    }

    // Parse and return JSON response
    const data = await response.json();
    return data as T;
  } catch (error) {
    // Re-throw ApiException as-is
    if (error instanceof ApiException) {
      throw error;
    }

    // Handle network errors
    if (error instanceof TypeError) {
      throw new ApiException(
        'Network error: Unable to connect to the server. Please check your connection.',
        0
      );
    }

    // Handle other errors
    throw new ApiException(
      error instanceof Error ? error.message : 'An unexpected error occurred'
    );
  }
}

// Helper for GET requests
export async function apiGet<T>(endpoint: string): Promise<T> {
  return apiClient<T>(endpoint, { method: 'GET' });
}

// Helper for POST requests
export async function apiPost<T>(endpoint: string, data: unknown): Promise<T> {
  return apiClient<T>(endpoint, {
    method: 'POST',
    body: JSON.stringify(data),
  });
}
