export default function Footer() {
  const currentYear = new Date().getFullYear();
  
  return (
    <footer className="bg-dark-darker text-gray-300 mt-auto border-t border-dark-border">
      <div className="container mx-auto px-4 py-6">
        <div className="text-center">
          <p className="text-sm">
            &copy; {currentYear} Clinic Appointment Booking System. All rights reserved.
          </p>
        </div>
      </div>
    </footer>
  );
}
