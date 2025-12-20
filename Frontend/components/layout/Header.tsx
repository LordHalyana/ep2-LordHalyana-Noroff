import Link from 'next/link';

export default function Header() {
  return (
    <header className="bg-dark-darker text-white shadow-md border-b border-dark-border">
      <div className="container mx-auto px-4 py-4">
        <nav className="flex items-center justify-between">
          <Link href="/" className="flex items-center space-x-2">
            <h1 className="text-2xl font-bold hover:text-blue-400 transition-colors cursor-pointer">Clinic Booking</h1>
          </Link>
          
          <ul className="flex space-x-6">
            <li>
              <Link 
                href="/" 
                className="hover:text-blue-400 transition-colors font-medium"
              >
                Home
              </Link>
            </li>
            <li>
              <Link 
                href="/search" 
                className="hover:text-blue-400 transition-colors font-medium"
              >
                Search Doctors
              </Link>
            </li>
          </ul>
        </nav>
      </div>
    </header>
  );
}
