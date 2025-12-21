interface CardProps {
  children: React.ReactNode;
  className?: string;
}

export default function Card({ children, className = '' }: CardProps) {
  return (
    <div
      className={`bg-[#242424] rounded-lg shadow-2xl border border-gray-700/50 ${className}`}
    >
      {children}
    </div>
  );
}
