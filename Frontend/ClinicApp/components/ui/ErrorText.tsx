import { formStyles } from '@/lib/utils/formStyles';

interface ErrorTextProps {
  message?: string;
}

export default function ErrorText({ message }: ErrorTextProps) {
  if (!message) return null;
  return <p className={formStyles.errorText}>{message}</p>;
}
