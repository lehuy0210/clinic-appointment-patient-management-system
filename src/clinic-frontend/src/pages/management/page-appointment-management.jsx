import { useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import Navbar from '../../components/common/navbar';
import Footer from '../../components/common/footer';
import AppointmentManager from '../../components/management/appointment-management';
import '../../css/management/page-appointment-management.css';

const ALLOWED_ADMIN_ROLES = ['VT-01', 'VT-02', 'VT-03'];

export default function AppointmentManagementPage() {
  const navigate = useNavigate();

  useEffect(() => {
    const userStr = localStorage.getItem('user');
    let userObj = null;
    if (userStr && userStr !== 'undefined') {
      try {
        userObj = JSON.parse(userStr);
      } catch (e) {
        console.error('Lỗi đọc dữ liệu user:', e);
      }
    }

    const roleId = localStorage.getItem('roleId') || userObj?.roleId;

    console.log('>> Current User:', userObj);
    console.log('>> Current RoleId:', roleId);

    if (!userObj || !ALLOWED_ADMIN_ROLES.includes(roleId)) {
      console.warn('>> Không đủ quyền hoặc chưa đăng nhập. Điều hướng về /login');
      navigate('/login');
    }
  }, [navigate]);

  return (
    <div
      className="page-layout"
      style={{ backgroundColor: '#f9fafb', minHeight: '100vh', display: 'flex', flexDirection: 'column' }}
    >
      <Navbar />

      <main style={{ flex: 1, padding: '40px 20px', maxWidth: '1200px', margin: '0 auto', width: '100%' }}>
        <div className="admin-page-header">
          <h1>Quản lý lịch khám tổng hợp</h1>
          <p>Xem danh sách, xác nhận hoặc hủy lịch hẹn của bệnh nhân trên toàn hệ thống.</p>
        </div>

        <div className="admin-content-card">
          <AppointmentManager />
        </div>
      </main>

      <Footer />
    </div>
  );
}
