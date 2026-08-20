import { useState } from 'react';
import { Link } from 'react-router-dom';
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

  const handleLogout = () => {
    localStorage.removeItem('user');
    localStorage.removeItem('token');
    setUser(null);
    window.location.href = '/home';
  };

  return (
    <nav className="navbar-container">
      <div className="navbar-brand">
        <Link to="/home">
          <span className="logo-text">ClinicCare</span>
        </Link>
      </div>

      <div className="navbar-center">
        {user && user.roleId === 'VT-04' && (
          <Link to="/booking-appointment" className="btn-nav-booking">
            Đặt lịch khám
          </Link>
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
                {user.roleId === 'VT-02' || user.roleId === 'VT-01' ? (
                  <Link to="/register-schedule" className="dropdown-item">
                    Đăng ký lịch & chuyên khoa
                  </Link>
                ) : (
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
