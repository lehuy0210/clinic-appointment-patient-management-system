import { Link } from 'react-router-dom';
import { apiClient } from '../../services/api';
import '../../css/common/navbar.css';

export default function Navbar() {
  const getUser = () => {
    try {
      const savedUser = localStorage.getItem('user');
      if (!savedUser || savedUser === 'undefined') return null;
      return JSON.parse(savedUser);
    } catch (error) {
      console.error('Lỗi đọc thông tin user từ localStorage:', error);
      return null;
    }
  };

  const user = getUser();

  const handleLogout = async () => {
    try {
      const response = await apiClient.post('/api/v1/users/logout');

      const resData = response.data;
      const successMessage = resData?.success?.message || resData?.message || 'Đăng xuất thành công.';

      localStorage.removeItem('user');

      sessionStorage.setItem(
        'toastMessage',
        JSON.stringify({
          type: 'success',
          text: successMessage,
        })
      );

      window.location.reload();
    } catch (err) {
      console.error('Lỗi khi đăng xuất:', err);
    }
  };

  return (
    <nav className="navbar-container">
      <Link to="/home" className="navbar-logo">
        ClinicBooking
      </Link>

      <div className="navbar-links">
        {user ? (
          <div className="user-menu">
            <span className="user-greeting">
              Xin chào, <strong>{user.username || 'Người dùng'}</strong>
            </span>
            <button onClick={handleLogout} className="btn-logout">
              Đăng xuất
            </button>
          </div>
        ) : (
          <>
            <Link to="/login" className="btn-login">
              Đăng nhập
            </Link>
            <Link to="/register" className="btn-register">
              Đăng ký
            </Link>
          </>
        )}
      </div>
    </nav>
  );
}
