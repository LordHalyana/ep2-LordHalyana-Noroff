![](http://images.restapi.co.za/pvt/Noroff-64.png)

# Noroff

# Back-end Development Year 2

# Clinic Appointment Booking System - Frontend

This is the frontend web application for the Clinic Appointment Booking System, built with Next.js 16, React 19, TypeScript, and Tailwind CSS.

## 🚀 Getting Started

### Prerequisites

- Node.js 18+ installed
- npm, yarn, pnpm, or bun package manager
- Backend API running (default: http://localhost:5049)

### Opening the Project

**Option 1: Open from Root (Recommended)**

```bash
# From repository root
cd Frontend/ClinicApp
code .
```

**Option 2: Direct Navigation**

```bash
cd jan25ft-ep2-LordHalyana/Frontend/ClinicApp
npm install
```

### Environment Setup

1. Copy the example environment file:

```bash
cp .env.example .env.local
```

2. Update `.env.local` with your backend API URL:

**For same-machine development:**

```env
NEXT_PUBLIC_API_BASE_URL=http://localhost:5049
```

**For cross-device/network access:**
Replace `localhost` with your machine's IP address (e.g., `192.168.1.2`):

```env
NEXT_PUBLIC_API_BASE_URL=http://192.168.1.2:5049
```

Also update `next.config.ts` to use the same IP in the rewrites destination.

### Running the Application

1. Install dependencies:

```bash
npm install
```

2. Start the development server:

```bash
npm run dev
```

3. Open your browser:

- **Local**: http://localhost:3000
- **Network**: http://YOUR_IP:3000

The application will auto-reload when you edit files.

---

## 📱 PAGES & FEATURES

### 🏠 Home Page (`/`)

**Purpose:** Book new appointments

**Features:**

- ✅ Patient information input (name, date of birth, email)
- ✅ Doctor selection with real-time filtering by speciality and clinic
- ✅ Category selection (consultation type)
- ✅ Clinic selection
- ✅ Date picker with 3-month advance booking window
- ✅ Time slot selection with conflict detection
- ✅ Appointment duration selector (15/30/45/60 minutes)
- ✅ Real-time validation with user-friendly error messages
- ✅ Loading states for all async operations
- ✅ Success/error toast notifications

**User Flow:**

1. Enter patient information
2. Select medical category
3. Choose clinic location
4. Pick doctor speciality and specific doctor
5. Select date and available time slot
6. Choose appointment duration
7. Submit booking

---

### 🔍 Doctor Search Page (`/search`)

**Purpose:** Search for doctors by name

**Features:**

- ✅ Real-time search as you type
- ✅ Search by first name or last name
- ✅ Results display doctor's full name, clinic, and speciality
- ✅ Debounced search input (prevents excessive API calls)
- ✅ Loading state during search
- ✅ Empty state when no results found
- ✅ Error handling for failed searches

**Search Behavior:**

- Minimum 2 characters required
- Case-insensitive matching
- Searches both first and last names

---

## 🧩 COMPONENTS

<details>
<summary><b>Feature Components (4)</b></summary>

#### `AppointmentForm.tsx`

**Purpose:** Main appointment booking orchestration

**Responsibilities:**

- Manages form state (patient data, selections, validation errors)
- Coordinates all child components
- Handles form submission and API integration
- Displays success/error messages via Toast

**Props:**

- `doctors`, `categories`, `clinics` - Reference data from API
- `onSubmit` - Callback for form submission

---

#### `PatientInfoFields.tsx`

**Purpose:** Patient personal information input

**Fields:**

- First Name (required)
- Last Name (required)
- Date of Birth (required, max: today)
- Email (optional, validated)

**Validation:**

- Name trimming on blur
- Age validation (must be 18+)
- Email format validation

---

#### `DateTimePicker.tsx`

**Purpose:** Date and time slot selection with conflict detection

**Features:**

- Date input (min: today, max: +3 months)
- Time slot dropdown (8 AM - 6 PM, 15-minute intervals)
- Fetches booked slots from backend
- Disables unavailable times
- Shows "(Booked)" for conflicting slots

**Business Rules:**

- Booking window: 3 months from today
- Business hours: 8:00 AM - 6:00 PM
- Slot interval: 15 minutes

---

#### `DurationSelector.tsx`

**Purpose:** Appointment duration selection

**Options:**

- 15 minutes
- 30 minutes
- 45 minutes
- 60 minutes

**Default:** 30 minutes

</details>

<details>
<summary><b>UI Components (6)</b></summary>

#### `Card.tsx`

**Purpose:** Reusable container with consistent styling

**Style:**

- Background: `#242424`
- Shadow: `shadow-2xl`
- Border radius: `rounded-lg`
- Default padding: `p-8`

---

#### `FormSelect.tsx`

**Purpose:** Generic dropdown component with loading/error states

**Features:**

- Loading state with placeholder
- Error state with red border
- Disabled state support
- Custom option rendering
- Required field indicator
- Helper text support

**Used For:**

- Doctor selection
- Category selection
- Clinic selection
- Time slot selection

---

#### `LoadingSpinner.tsx`

**Purpose:** Consistent loading indicator

**Sizes:**

- `sm` - 24px (inline)
- `md` - 40px (default)
- `lg` - 64px (page load)

**Style:** Cyan spinning border

---

#### `Toast.tsx`

**Purpose:** Notification system for success/error messages

**Types:**

- Success (green)
- Error (red)
- Info (cyan)

**Features:**

- Auto-dismiss (5-7 seconds)
- Manual close button
- Fade in/out animation
- Positioned top-right

---

#### `ErrorText.tsx`

**Purpose:** Validation error display

**Style:**

- Red text (`#ef4444`)
- Small font size
- Top margin

---

#### `PageHeader.tsx`

**Purpose:** Consistent page title styling

**Features:**

- Large heading (text-4xl)
- Bottom margin
- White text

</details>

<details>
<summary><b>Layout Components (2)</b></summary>

#### `Header.tsx`

**Purpose:** Global navigation header

**Features:**

- Clinic logo/branding
- Navigation links (Home, Search Doctors)
- Sticky positioning
- Dark theme styling

---

#### `Footer.tsx`

**Purpose:** Global footer

**Content:**

- Copyright information
- Assignment details
- Dark theme styling

</details>

---

## 📚 LIB UTILITIES

<details>
<summary><b>API Layer (`lib/api/`)</b></summary>

**Files (5):**

- `appointments.ts` - Create appointments, get unavailable slots
- `categories.ts` - Fetch appointment categories
- `clinics.ts` - Fetch clinic locations
- `doctors.ts` - Fetch/search doctors
- `patients.ts` - Lookup/create patients

**Pattern:**

```typescript
export async function getResource(): Promise<Type[]> {
  return apiRequest<Type[]>("/api/Resource");
}
```

</details>

<details>
<summary><b>Hooks (`lib/hooks/`)</b></summary>

#### `useApi.ts`

**Purpose:** Custom hook for API data fetching

**Returns:**

```typescript
{
  data: T | null,
  loading: boolean,
  error: string | null,
  refetch: () => Promise<void>
}
```

**Benefits:**

- Centralized loading/error state management
- Automatic error handling
- Type-safe responses
- Reusable across components

</details>

<details>
<summary><b>Utils (`lib/utils/`)</b></summary>

#### `formStyles.ts`

**Purpose:** Centralized form styling (single source of truth)

**Exports:**

- `input` - Default input styling
- `inputError` - Error state input
- `select` - Dropdown styling
- `selectError` - Error state dropdown
- `label` - Label styling
- `errorText` - Error message styling

---

#### `validation.ts`

**Purpose:** Client-side validation utilities

**Functions:**

- `validateEmail(email)` - Email format validation
- `validateDateOfBirth(dob)` - Age 18+ validation
- `validateRequired(value)` - Required field check

---

#### `errors.ts`

**Purpose:** Error message extraction from API responses

**Function:**

```typescript
getErrorMessage(error: unknown, fallback: string): string
```

Handles Axios errors, API error responses, and unknown errors.

</details>

<details>
<summary><b>Constants (`lib/constants/`)</b></summary>

#### `app.ts`

**Purpose:** Application-wide constants

**Exports:**

- `TOAST_DURATION` - Success/error/info durations
- `BUSINESS_HOURS` - Clinic operating hours (8-18)
- `BOOKING_CONSTRAINTS` - Max advance months (3)

</details>

<details>
<summary><b>Types (`lib/types.ts`)</b></summary>

**Interfaces (7):**

- `Doctor` - Doctor entity with relationships
- `Category` - Appointment category
- `Clinic` - Clinic location
- `Patient` - Patient information
- `Appointment` - Appointment details
- `UnavailableSlot` - Booked time slot
- `DoctorSearchResult` - Search result format

</details>

---

## 🎨 STYLING

### Design System

**Framework:** Tailwind CSS 4

**Theme:**

- Dark background with radial gradient
- Accent color: Cyan (`#06b6d4`)
- Card background: `#242424`
- Input background: `#1a1a1a`

**Typography:**

- Font: Geist (Vercel's font)
- Headings: Bold, white text
- Body: Gray-200

**Spacing:**

- Consistent Tailwind scale (4, 6, 8)
- Section spacing: `space-y-6`

**Components:**

- Unified Card component for containers
- Centralized formStyles for inputs
- Smooth transitions (`duration-200`)
- Hover effects on interactive elements

---

## 📋 PROJECT STRUCTURE

```
Frontend/
└── ClinicApp/                   # Next.js application
    ├── app/                     # Next.js App Router
    │   ├── globals.css          # Global styles + dark theme
    │   ├── layout.tsx           # Root layout with Header/Footer
    │   ├── page.tsx             # Home page (booking)
    │   └── search/
    │       └── page.tsx         # Doctor search page
    │
    ├── components/
    │   ├── booking/             # Feature components (4 files)
    │   │   ├── AppointmentForm.tsx
    │   │   ├── DateTimePicker.tsx
    │   │   ├── DurationSelector.tsx
    │   │   └── PatientInfoFields.tsx
    │   ├── layout/              # Layout components (2 files)
    │   │   ├── Header.tsx
    │   │   └── Footer.tsx
    │   └── ui/                  # Reusable UI components (6 files)
    │       ├── Card.tsx
    │       ├── ErrorText.tsx
    │       ├── FormSelect.tsx
    │       ├── LoadingSpinner.tsx
    │       ├── PageHeader.tsx
    │       └── Toast.tsx
    │
    ├── lib/
    │   ├── api/                 # API client functions (5 files)
    │   │   ├── appointments.ts
    │   │   ├── categories.ts
    │   │   ├── clinics.ts
    │   │   ├── doctors.ts
    │   │   └── patients.ts
    │   ├── hooks/               # Custom React hooks (1 file)
    │   │   └── useApi.ts
    │   ├── utils/               # Utility functions (3 files)
    │   │   ├── errors.ts
    │   │   ├── formStyles.ts
    │   │   └── validation.ts
    │   ├── constants/           # App constants (1 file)
    │   │   └── app.ts
    │   ├── api.ts               # Base API client (Axios setup)
    │   └── types.ts             # TypeScript interfaces (7 types)
    │
    ├── public/                  # Static assets
    ├── .env.local               # Environment variables (not committed)
    ├── .env.example             # Environment template
    ├── next.config.ts           # Next.js configuration
    ├── tailwind.config.ts       # Tailwind CSS configuration
    ├── tsconfig.json            # TypeScript configuration
    └── package.json             # Dependencies and scripts
```

**Total Files:**

- **Pages:** 2 (Home, Search)
- **Components:** 14 (4 feature + 6 UI + 2 layout + 2 page)
- **API Functions:** 5
- **Utilities:** 3
- **Hooks:** 1
- **Types:** 1 (7 interfaces)
- **Constants:** 1

---

## 🔧 CONFIGURATION

### Environment Variables

```env
NEXT_PUBLIC_API_BASE_URL=http://localhost:5049
```

**Note:** `NEXT_PUBLIC_` prefix makes it accessible in browser.

---

### Next.js Config (`next.config.ts`)

**Features:**

- Rewrites for API proxy (avoids CORS in development)
- TypeScript strict mode enabled
- Turbopack for fast compilation

---

### Tailwind Config (`tailwind.config.ts`)

**Custom Theme:**

```typescript
colors: {
  primary: {
    DEFAULT: '#06b6d4',  // Cyan
    dark: '#0e7490',
  },
  dark: {
    bg: '#1a1a1a',
    card: '#242424',
    border: '#333333',
    hover: '#2a2a2a',
  },
  success: '#22c55e',
  error: '#ef4444',
  warning: '#f59e0b',
}
```

---

## 📦 DEPENDENCIES

### Production Dependencies

```json
{
  "next": "16.0.5", // React framework
  "react": "19.2.0", // UI library
  "react-dom": "19.2.0" // React DOM renderer
}
```

**Note:** Uses latest Next.js 16 with Turbopack and React 19.

---

### Development Dependencies

```json
{
  "@tailwindcss/postcss": "^4", // Tailwind v4
  "@types/node": "^20", // Node.js types
  "@types/react": "^19", // React types
  "@types/react-dom": "^19", // React DOM types
  "eslint": "^9", // Linting
  "eslint-config-next": "16.0.5", // Next.js ESLint config
  "tailwindcss": "^4", // CSS framework
  "typescript": "^5" // TypeScript compiler
}
```

---

## 📜 SCRIPTS

```bash
npm run dev      # Start development server (http://localhost:3000)
npm run build    # Build for production
npm run start    # Start production server
npm run lint     # Run ESLint
```

---

## REFERENCES

### Learning Resources

- **Next.js Documentation**: https://nextjs.org/docs
  - Used for App Router, Server Components, and routing
- **React Documentation**: https://react.dev
  - Used for hooks, state management, and component patterns
- **TypeScript Documentation**: https://www.typescriptlang.org/docs
  - Used for type safety and interfaces
- **Tailwind CSS Documentation**: https://tailwindcss.com/docs
  - Used for utility-first styling and responsive design

### Code Assistance

- **GitHub Copilot**: Used throughout the project for:
  - Code completion and suggestions
  - Refactoring assistance
  - Documentation generation
  - Debugging
  - In-depth code analysis and quality reviews

**Common Copilot Analysis Prompt:**

The following prompt was used extensively for in-depth code analysis:

> In the docs folder, update in-depth analysis files (a total of 7 different .md files).  
> Let's identify:
>
> - Duplicated code
> - Bad practices
> - Design flaws
> - What we should make into components
> - Suggestions for styling/theming consistency
> - Deprecated/unused code
> - Overengineering
>
> **Key Principles Applied:**
>
> 1. YAGNI - You Aren't Gonna Need It
> 2. KISS - Keep It Simple, Stupid
> 3. Assignment Focus - Meet requirements, don't go overboard
> 4. Professional Quality - High standards without over-engineering
> 5. Maintainability - Simple code is maintainable code

This prompt helped identify areas for improvement while maintaining focus on assignment requirements and avoiding unnecessary complexity.

<details>
<summary><b>Files analyzed and improved with GitHub Copilot</b></summary>

#### Pages (2 files)

- `app/page.tsx` - Home page with appointment booking
- `app/search/page.tsx` - Doctor search functionality

#### Feature Components (4 files)

- `components/booking/AppointmentForm.tsx` - Main form orchestration
- `components/booking/PatientInfoFields.tsx` - Patient data inputs
- `components/booking/DateTimePicker.tsx` - Date/time selection with conflict detection
- `components/booking/DurationSelector.tsx` - Appointment duration picker

#### UI Components (6 files)

- `components/ui/Card.tsx` - Reusable container component
- `components/ui/FormSelect.tsx` - Generic dropdown with states
- `components/ui/LoadingSpinner.tsx` - Loading indicator
- `components/ui/Toast.tsx` - Notification system with auto-dismiss
- `components/ui/ErrorText.tsx` - Validation error display
- `components/ui/PageHeader.tsx` - Page title component

#### Layout Components (2 files)

- `components/layout/Header.tsx` - Global navigation
- `components/layout/Footer.tsx` - Global footer

#### API Layer (6 files)

- `lib/api.ts` - Base API client configuration
- `lib/api/appointments.ts` - Appointment API calls
- `lib/api/categories.ts` - Category API calls
- `lib/api/clinics.ts` - Clinic API calls
- `lib/api/doctors.ts` - Doctor API calls
- `lib/api/patients.ts` - Patient API calls

#### Hooks (1 file)

- `lib/hooks/useApi.ts` - Custom data fetching hook

#### Utilities (3 files)

- `lib/utils/formStyles.ts` - Centralized form styling
- `lib/utils/validation.ts` - Client-side validation functions
- `lib/utils/errors.ts` - Error message extraction

#### Constants & Types (2 files)

- `lib/constants/app.ts` - Application constants
- `lib/types.ts` - TypeScript interface definitions

#### Configuration (4 files)

- `next.config.ts` - Next.js configuration
- `tailwind.config.ts` - Tailwind theme customization
- `tsconfig.json` - TypeScript compiler options
- `app/globals.css` - Global styles and dark theme

**Total: 31 files** analyzed and enhanced with GitHub Copilot assistance

</details>

### Third-Party Libraries

**All dependencies are official packages:**

- `next` (Vercel) - React framework
- `react` & `react-dom` (Meta/Facebook) - UI library
- `typescript` (Microsoft) - Type safety
- `tailwindcss` (Tailwind Labs) - CSS framework
- `eslint` (OpenJS Foundation) - Code linting

**No additional third-party libraries were used** - the project uses only modern browser APIs and React built-ins.

### Acknowledgments

This project was completed as **individual work** for Noroff EP2.

No code was directly copied from other students or external sources beyond what is documented above.

---
