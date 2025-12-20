// Application Constants, Timing/intervals

// Toast notification display durations (in milliseconds)
export const TOAST_DURATION = {
  SUCCESS: 6000,
  ERROR: 7000,
  INFO: 5000,
} as const;

// Business hours configuration for appointment booking
export const BUSINESS_HOURS = {
  START_HOUR: 8,
  END_HOUR: 18,
  SLOT_INTERVAL_MINUTES: 15,
} as const;

// Booking constraints and limitations
export const BOOKING_CONSTRAINTS = {
  MAX_ADVANCE_MONTHS: 3,
} as const;
