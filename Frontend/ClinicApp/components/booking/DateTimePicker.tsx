'use client';

import { useState, useEffect } from 'react';
import { getBookedSlots } from '@/lib/api/appointments';
import { BUSINESS_HOURS, BOOKING_CONSTRAINTS } from '@/lib/constants/app';
import { formStyles } from '@/lib/utils/formStyles';
import ErrorText from '@/components/ui/ErrorText';

interface DateTimePickerProps {
  appointmentDate: string;
  onChange: (date: string) => void;
  error?: string;
  doctorId: number | null;
  duration: number;
}

export default function DateTimePicker({
  appointmentDate,
  onChange,
  error,
  doctorId,
  duration,
}: DateTimePickerProps) {
  const [selectedDate, setSelectedDate] = useState('');
  const [selectedTime, setSelectedTime] = useState('');
  const [timeSlots, setTimeSlots] = useState<string[]>([]);
  const [bookedSlots, setBookedSlots] = useState<Set<string>>(new Set());
  const [checkingAvailability, setCheckingAvailability] = useState(false);

  // Get minimum date (today)
  const today = new Date().toISOString().slice(0, 10);
  
  // Get maximum date (configurable months from now)
  const maxDate = new Date();
  maxDate.setMonth(maxDate.getMonth() + BOOKING_CONSTRAINTS.MAX_ADVANCE_MONTHS);
  const maxDateString = maxDate.toISOString().slice(0, 10);

  // Parse existing appointmentDate if provided
  useEffect(() => {
    if (appointmentDate) {
      const date = new Date(appointmentDate);
      setSelectedDate(date.toISOString().slice(0, 10));
      setSelectedTime(date.toTimeString().slice(0, 5));
    }
  }, [appointmentDate]);

  // Generate time slots and check availability
  useEffect(() => {
    // Generate all possible time slots based on business hours
    const slots: string[] = [];
    for (let hour = BUSINESS_HOURS.START_HOUR; hour < BUSINESS_HOURS.END_HOUR; hour++) {
      for (let minute = 0; minute < 60; minute += BUSINESS_HOURS.SLOT_INTERVAL_MINUTES) {
        const timeStr = `${hour.toString().padStart(2, '0')}:${minute.toString().padStart(2, '0')}`;
        slots.push(timeStr);
      }
    }
    setTimeSlots(slots);

    if (!selectedDate || !doctorId || duration === 0) {
      setBookedSlots(new Set());
      return;
    }

    const fetchAvailability = async () => {
      setCheckingAvailability(true);
      try {
        const unavailable = await getBookedSlots(doctorId, selectedDate);
        
        // Find which slots are booked
        const bookedSlotsSet = new Set<string>();
        
        unavailable.forEach((booking) => {
          // Parse backend UTC datetime strings
          const bookingStartUTC = new Date(booking.startTime);
          const bookingEndUTC = new Date(booking.endTime);
          
          // Get local date in YYYY-MM-DD format
          const bookingLocalDate = bookingStartUTC.toISOString().split('T')[0];
          
          // Only process bookings for the selected date (in local time)
          if (bookingLocalDate !== selectedDate) {
            return;
          }
          
          // Get the local time components in minutes from midnight
          const bookingStartMinutes = bookingStartUTC.getHours() * 60 + bookingStartUTC.getMinutes();
          const bookingEndMinutes = bookingEndUTC.getHours() * 60 + bookingEndUTC.getMinutes();
          
          // Check each slot to see if it conflicts
          slots.forEach((timeSlot) => {
            const [hours, minutes] = timeSlot.split(':').map(Number);
            const slotStartMinutes = hours * 60 + minutes;
            const slotEndMinutes = slotStartMinutes + duration;
            
            // Check for overlap: slot starts before booking ends AND slot ends after booking starts
            const overlaps = (slotStartMinutes < bookingEndMinutes && slotEndMinutes > bookingStartMinutes);
            
            if (overlaps) {
              bookedSlotsSet.add(timeSlot);
            }
          });
        });

        setBookedSlots(bookedSlotsSet);
        
        // If currently selected time is now booked, clear it
        if (selectedTime && bookedSlotsSet.has(selectedTime)) {
          setSelectedTime('');
          onChange('');
        }
      } catch (error) {
        console.error('Failed to fetch appointment availability:', error);
        setBookedSlots(new Set());
      } finally {
        setCheckingAvailability(false);
      }
    };

    fetchAvailability();
  }, [selectedDate, doctorId, duration, selectedTime, onChange]);

  // Handle date change
  const handleDateChange = (newDate: string) => {
    setSelectedDate(newDate);
    // Reset time when date changes
    setSelectedTime(''); 
    
    // Clear the combined datetime
    onChange('');
  };

  // Handle time change
  const handleTimeChange = (newTime: string) => {
    setSelectedTime(newTime);
    
    if (selectedDate && newTime) {
      const combined = `${selectedDate}T${newTime}`;
      onChange(combined);
    } else {
      onChange('');
    }
  };

  // Extend formStyles with disabled state for time select
  const selectClass = `${formStyles.select} disabled:bg-dark-darker disabled:cursor-not-allowed disabled:text-gray-500 disabled:border-dark-border`;
  const selectErrorClass = `${formStyles.selectError} disabled:bg-dark-darker disabled:cursor-not-allowed disabled:text-gray-500 disabled:border-dark-border`;

  return (
    <div className="space-y-4">
      <div className="space-y-2">
        <label htmlFor="appointmentDate" className={formStyles.label}>
          Appointment Date <span className="text-red-400">*</span>
        </label>
        <input
          type="date"
          id="appointmentDate"
          value={selectedDate}
          onChange={(e) => handleDateChange(e.target.value)}
          min={today}
          max={maxDateString}
          className={error ? formStyles.inputError : formStyles.input}
          placeholder="YYYY-MM-DD"
          required
        />
        <p className="text-sm text-gray-400 mt-1">
          Select a date within the next 3 months
        </p>
      </div>

      <div className="space-y-2">
        <label htmlFor="appointmentTime" className={formStyles.label}>
          Appointment Time <span className="text-red-400">*</span>
        </label>
        <select
          id="appointmentTime"
          value={selectedTime}
          onChange={(e) => handleTimeChange(e.target.value)}
          disabled={!selectedDate || !doctorId || duration === 0 || checkingAvailability}
          className={error ? selectErrorClass : selectClass}
          required
        >
          <option value="">
            {!selectedDate
              ? '-- Select a date first --'
              : !doctorId
              ? '-- Select a doctor first --'
              : duration === 0
              ? '-- Select a duration first --'
              : checkingAvailability
              ? 'Loading available times...'
              : timeSlots.length - bookedSlots.size === 0
              ? '-- No available times --'
              : '-- Choose a time --'}
          </option>
          {timeSlots.map((slot) => {
            const isBooked = bookedSlots.has(slot);
            // Only render available slots
            if (isBooked) {
              return null;
            }
            return (
              <option 
                key={slot} 
                value={slot}
              >
                {slot}
              </option>
            );
          })}
        </select>
        <ErrorText message={error} />
        <p className="text-sm text-gray-400 mt-1">
          {selectedDate && doctorId && duration > 0 && !checkingAvailability && (
            <>
              {timeSlots.length - bookedSlots.size} of {timeSlots.length} time slots available
              {duration > 0 && ` (${duration} minute appointment)`}
            </>
          )}
        </p>
      </div>
    </div>
  );
}
