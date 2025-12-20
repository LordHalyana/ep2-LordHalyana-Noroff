interface PageHeaderProps {
  title: string;
  subtitle?: string;
}

/**
 * Reusable page header component for consistent page titles across the application
 * Provides responsive typography and optional subtitle support
 */
export default function PageHeader({ title, subtitle }: PageHeaderProps) {
  return (
    <div className="text-center mb-12">
      <h1 className="text-4xl md:text-5xl font-bold text-white mb-4">
        {title}
      </h1>
      {subtitle && (
        <p className="text-xl text-gray-300">
          {subtitle}
        </p>
      )}
    </div>
  );
}
