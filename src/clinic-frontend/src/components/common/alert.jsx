import { useEffect } from 'react'; 
import '../../css/common/alert.css';

const Icons = {
  success: () => (
    <svg fill="none" stroke="currentColor" viewBox="0 0 24 24" className="alert-icon">
      <path
        strokeLinecap="round"
        strokeLinejoin="round"
        strokeWidth="2"
        d="M9 12l2 2 4-4m6 2a9 9 0 11-18 0 9 9 0 0118 0z"
      ></path>
    </svg>
  ),
  error: () => (
    <svg fill="none" stroke="currentColor" viewBox="0 0 24 24" className="alert-icon">
      <path
        strokeLinecap="round"
        strokeLinejoin="round"
        strokeWidth="2"
        d="M12 8v4m0 4h.01M21 12a9 9 0 11-18 0 9 9 0 0118 0z"
      ></path>
    </svg>
  ),
};

export default function Alert({ type = 'error', message, onClose }) {
  useEffect(() => {
    if (!message || !onClose) return;

    const timer = setTimeout(() => {
      onClose();
    }, 1000);

    return () => clearTimeout(timer);
  }, [message, onClose]);

  if (!message) return null;

  return (
    <div className="toast-overlay">
      <div className={`alert-container alert-${type}`}>
        {type === 'success' ? <Icons.success /> : <Icons.error />}

        <span className="alert-message">{message}</span>

        {onClose && (
          <button type="button" className="alert-close-btn" onClick={onClose}>
            <svg width="18" height="18" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path strokeLinecap="round" strokeLinejoin="round" strokeWidth="2" d="M6 18L18 6M6 6l12 12"></path>
            </svg>
          </button>
        )}
      </div>
    </div>
  );
}
