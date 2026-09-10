import { useState } from 'react';
import { Link, useLocation, useNavigate } from 'react-router-dom';
import { apiClient } from '../../services/api';
import '../../css/common/navbar.css';

export default function Navbar() {
  const [user, setUser] = useState(() => {
    const savedUser = localStorage.getItem('user');
    if (savedUser && savedUser !== 'undefined') {
      return JSON.parse(savedUser);
    }
    return null;
  });

  const [isDropdownOpen, setIsDropdownOpen] = useState(false);
  const location = useLocation();
  const navigate = useNavigate();

const handleLogout = async () => {
    try {
      await apiClient.post('/api/v1/users/logout');

      sessionStorage.setItem(
        'toastMessage',
        JSON.stringify({
          type: 'success',
          text: 'Đăng xuất thành công.',
        })
      );
    } catch (err) {
      sessionStorage.setItem(
        'toastMessage',
        JSON.stringify({
          type: 'error',
          text: 'Đăng xuất thất bại, vui lòng thử lại.',
        })
      );
    } finally {
      localStorage.removeItem('user');
      localStorage.removeItem('token');
      setUser(null);
      
      navigate('/home'); 
    }
  };

  const isActive = (path) => location.pathname === path;

  return (
    <nav className="navbar-container">
      <div className="navbar-brand">
        <Link to="/home" className="logo-text">
          ClinicCare
        </Link>
      </div>

      <div className="navbar-center">
        {user && user.roleId === 'VT-04' && (
          <div className="navbar-nav-links">
            <Link to="/booking-appointment" className={`nav-link ${isActive('/booking-appointment') ? 'active' : ''}`}>
              Đặt lịch khám
            </Link>
            <Link
              to="/patient-appointments"
              className={`nav-link ${isActive('/patient-appointments') ? 'active' : ''}`}
            >
              Xem lịch khám
            </Link>
            <Link to="/examination-forms" className={`nav-link ${isActive('/examination-forms') ? 'active' : ''}`}>
              Xem phiếu khám
            </Link>
          </div>
        )}
      </div>

      <div className="navbar-actions">
        {user ? (
          <div className="user-dropdown" onClick={() => setIsDropdownOpen(!isDropdownOpen)}>
            <span className="welcome-text" style={{ cursor: 'pointer', userSelect: 'none' }}>
              Chào, {user.fullName || user.username} ▼
            </span>

            {isDropdownOpen && (
              <div className="dropdown-menu show-menu">
                {user.roleId === 'VT-02' && (
                  <Link to="/register-schedule" className="dropdown-item">
                    Đăng ký lịch & chuyên khoa
                  </Link>
                )}

                {user.roleId === 'VT-04' && (
                  <Link to="/patient-record" className="dropdown-item">
                    Xem thông tin hồ sơ
                  </Link>
                )}

                <button onClick={handleLogout} className="btn-nav-logout">
                  Đăng xuất
                </button>
              </div>
            )}
          </div>
        ) : (
          <Link to="/login" className="btn-nav-login">
            Đăng nhập
          </Link>
        )}
      </div>
    </nav>
  );
}
