'use client';

import { useState, useEffect, useRef } from 'react';
import Link from 'next/link';
import { searchDoctors } from '@/lib/api/doctors';
import { useToast } from '@/components/ui/Toast';
import LoadingSpinner from '@/components/ui/LoadingSpinner';
import Card from '@/components/ui/Card';
import { DoctorSearchResult } from '@/lib/types';
import { ApiException } from '@/lib/api';
import { getErrorMessage } from '@/lib/utils/errors';

export default function SearchDoctorsPage() {
  const [query, setQuery] = useState('');
  const [results, setResults] = useState<DoctorSearchResult[]>([]);
  const [isSearching, setIsSearching] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [searched, setSearched] = useState(false);
  const { showToast } = useToast();
  const debounceTimer = useRef<NodeJS.Timeout | null>(null);

  // Auto-search as user types (debounced)
  useEffect(() => {
    // Clear previous timer
    if (debounceTimer.current) {
      clearTimeout(debounceTimer.current);
    }

    // Don't search if query is empty or too short
    if (query.trim().length < 2) {
      setResults([]);
      setError(null);
      setSearched(false);
      return;
    }

    // Set new timer for debounced search
    debounceTimer.current = setTimeout(() => {
      performSearch(query.trim());
    }, 500); // Wait 500ms after user stops typing

    // Cleanup
    return () => {
      if (debounceTimer.current) {
        clearTimeout(debounceTimer.current);
      }
    };
  }, [query]);

  const performSearch = async (searchQuery: string) => {
    setIsSearching(true);
    setError(null);
    setSearched(true);

    try {
      const doctors = await searchDoctors(searchQuery);
      setResults(doctors);
    } catch (err) {
      if (err instanceof ApiException && err.statusCode === 404) {
        const message = 'No doctors found matching your search';
        setError(message);
        setResults([]);
      } else {
        const message = getErrorMessage(err, 'An error occurred while searching');
        setError(message);
        setResults([]);
      }
    } finally {
      setIsSearching(false);
    }
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    
    if (!query.trim()) {
      setError('Please enter a search term');
      showToast('Please enter a search term', 'warning');
      return;
    }

    // Cancel debounce and search immediately
    if (debounceTimer.current) {
      clearTimeout(debounceTimer.current);
    }
    
    await performSearch(query.trim());
  };

  return (
    <div className="min-h-screen bg-dark text-white py-12 px-4">
      <div className="max-w-4xl mx-auto">
        {/* Search box */}
        <Card className="shadow-2xl p-8 mb-8">
          <div className="mb-8">
            <h1 className="text-4xl font-bold mb-2 text-white">Find a Doctor</h1>
            <p className="text-gray-400">Search by first name or last name</p>
          </div>
          
          <form onSubmit={handleSubmit} className="space-y-6">
            <div>
              <label htmlFor="search" className="block text-sm font-medium text-gray-300 mb-2">
                Doctor Name
              </label>
              <div className="flex gap-4">
                <input
                  type="text"
                  id="search"
                  value={query}
                  onChange={(e) => {
                    setQuery(e.target.value);
                    setError(null);
                  }}
                  placeholder="Type to search (minimum 2 characters)..."
                  className="flex-1 w-full px-4 py-3 bg-dark-input border-2 border-dark-border-light rounded-md text-white placeholder-gray-500 focus:outline-none focus:ring-2 focus:ring-blue-500 focus:border-blue-500 shadow-sm"
                  autoFocus
                />
                <button
                  type="submit"
                  disabled={isSearching || query.trim().length < 2}
                  className="px-8 py-3 bg-blue-600 hover:bg-blue-700 text-white font-medium rounded-md transition-colors duration-200 focus:outline-none focus:ring-2 focus:ring-blue-500 focus:ring-offset-2 focus:ring-offset-dark disabled:bg-gray-700 disabled:cursor-not-allowed"
                >
                  {isSearching ? 'Searching...' : 'Search'}
                </button>
              </div>
              {error && (
                <p className="mt-2 text-red-400 text-sm">{error}</p>
              )}
              {query.trim().length > 0 && query.trim().length < 2 && (
                <p className="mt-2 text-gray-400 text-sm">Type at least 2 characters to search</p>
              )}
            </div>
          </form>
        </Card>

        {/* Results */}
        {isSearching && (
          <div className="text-center py-12">
            <LoadingSpinner size="lg" />
            <p className="mt-4 text-gray-300">Searching...</p>
          </div>
        )}

        {!isSearching && searched && results.length === 0 && query.trim().length >= 2 && (
          <Card className="p-8 text-center">
            <p className="text-gray-400 text-lg">No doctors found matching &quot;{query}&quot;</p>
            <p className="text-gray-500 text-sm mt-2">Try searching with a different name</p>
          </Card>
        )}

        {!isSearching && results.length > 0 && (
          <div className="space-y-4">
            <h2 className="text-2xl font-semibold mb-4">
              Found {results.length} doctor{results.length !== 1 ? 's' : ''}
            </h2>
            {results.map((doctor, index) => (
              <Card
                key={doctor.id || `doctor-${index}`}
                className="p-6 hover:bg-dark-input hover:border-dark-border-light transition-all duration-200"
              >
                <div className="flex flex-col md:flex-row md:items-center md:justify-between gap-4">
                  <div className="flex-1">
                    <h3 className="text-xl font-semibold text-white mb-2">
                      Dr. {doctor.fullName}
                    </h3>
                    <div className="space-y-1 text-gray-300">
                      <p className="flex items-center gap-2">
                        <span className="text-blue-400">🏥</span>
                        <span className="font-medium">Clinic:</span>
                        <span>{doctor.clinicName}</span>
                      </p>
                      <p className="flex items-center gap-2">
                        <span className="text-green-400">⚕️</span>
                        <span className="font-medium">Speciality:</span>
                        <span>{doctor.specialityName}</span>
                      </p>
                    </div>
                  </div>
                  <div>
                    <Link
                      href={`/?doctorId=${doctor.id}`}
                      className="inline-block px-8 py-3 bg-blue-600 hover:bg-blue-700 text-white font-medium rounded-md transition-colors duration-200"
                    >
                      Book Appointment
                    </Link>
                  </div>
                </div>
              </Card>
            ))}
          </div>
        )}
      </div>
    </div>
  );
}
