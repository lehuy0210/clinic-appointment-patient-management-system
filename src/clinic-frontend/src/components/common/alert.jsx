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
  confirm: () => (
    <svg fill="none" stroke="currentColor" viewBox="0 0 24 24" className="alert-icon">
      <path strokeLinecap="round" strokeLinejoin="round" strokeWidth="2" d="M12 9v2m0 4h.01m-6.938 4h13.856c1.54 0 2.502-1.667 1.732-3L13.732 4c-.77-1.333-2.694-1.333-3.464 0L3.34 16c-.77 1.333.192 3 1.732 3z"></path>
    </svg>
  ),
};

export default function Alert({ type = 'error', message, onClose, onConfirm }) {
  useEffect(() => {
    if (!message || !onClose || type === 'confirm') return;

    const timer = setTimeout(() => {
      onClose();
    }, 2500);

    return () => clearTimeout(timer);
  }, [message, onClose, type]);

  if (!message) return null;

  return (
    <div className={type === 'confirm' ? "toast-overlay confirm-overlay" : "toast-overlay"}>
      <div className={`alert-container alert-${type}`}>
        {type === 'success' && <Icons.success />}
        {type === 'error' && <Icons.error />}
        {type === 'confirm' && <Icons.confirm />}

        <div className="alert-content">
          <span className="alert-message">{message}</span>

          {type === 'confirm' && (
            <div className="alert-actions">
              <button className="btn-confirm-alert" onClick={onConfirm}>Đồng ý hủy</button>
              <button className="btn-cancel-alert" onClick={onClose}>Không</button>
            </div>
          )}
        </div>

        {type !== 'confirm' && onClose && (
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
