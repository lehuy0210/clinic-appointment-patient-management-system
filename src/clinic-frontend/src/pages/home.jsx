import { useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import Navbar from '../components/common/navbar.jsx';
import Footer from '../components/common/footer.jsx';
import Alert from '../components/common/alert.jsx';
import Booking from '../components/appointments/booking.jsx';
import SpecialtyList from '../components/doctors/specialty-list.jsx';
import DoctorList from '../components/doctors/doctor-list.jsx';
import '../css/home.css';

export default function Home() {
  const navigate = useNavigate();

  const [user] = useState(() => {
    const savedUser = localStorage.getItem('user');
    if (savedUser && savedUser !== 'undefined') {
      return JSON.parse(savedUser);
    }
    return null;
  });

  const [toast, setToast] = useState(() => {
    const msg = sessionStorage.getItem('toastMessage');
    if (msg) {
      try {
        sessionStorage.removeItem('toastMessage');
        return JSON.parse(msg);
      } catch (e) {
        console.error('Lỗi đọc toast:', e);
      }
    }
    return null;
  });

  useEffect(() => {
    if (toast) {
      const timer = setTimeout(() => {
        setToast(null);
      }, 3500);
      return () => clearTimeout(timer);
    }
  }, [toast]);

  const roleId = user?.roleId || localStorage.getItem('roleId');
  const isPatient = roleId === 'VT-04';
  const isStaff = ['VT-01', 'VT-02', 'VT-03'].includes(roleId);

  const getRoleName = (id) => {
    switch (id) {
      case 'VT-01':
        return 'Quản trị viên';
      case 'VT-02':
        return 'Bác sĩ';
      case 'VT-03':
        return 'Lễ tân';
      default:
        return 'Nhân viên';
    }
  };

  const [selectedSpecialty, setSelectedSpecialty] = useState(null);

  const actionButtonStyle = {
    backgroundColor: '#0284c7',
    color: 'white',
    padding: '12px 24px',
    fontSize: '15px',
    borderRadius: '8px',
    border: 'none',
    cursor: 'pointer',
    fontWeight: '500',
    boxShadow: '0 4px 6px -1px rgba(2, 132, 199, 0.2)',
  };

  return (
    <div className="home-container">
      <Navbar />

      <main>
        {toast && <Alert type={toast.type} message={toast.text} onClose={() => setToast(null)} />}

        <section className="home-hero">
          <h1>HỆ THỐNG QUẢN LÝ ĐẶT LỊCH KHÁM</h1>
          <p>Giải pháp tối ưu kết nối bệnh nhân, đặt lịch khám nhanh chóng.</p>
        </section>

        <section id="main-content-section" className="home-content-section" style={{ padding: '40px 20px' }}>
          {isPatient && (
            <div
              className="patient-view"
              style={{ maxWidth: '1150px', margin: '0 auto', display: 'flex', flexDirection: 'column', gap: '40px' }}
            >
              {!selectedSpecialty ? (
                <div className="specialty-card-wrapper" style={{ animation: 'fadeIn 0.4s ease-in-out' }}>
                  <h2 style={{ color: '#0284c7', marginBottom: '20px', textAlign: 'center' }}>Khám phá Chuyên khoa</h2>
                  <SpecialtyList
                    selectedSpecialty={selectedSpecialty}
                    onSelectSpecialty={(spec) => setSelectedSpecialty(spec)}
                  />
                </div>
              ) : (
                <div style={{ animation: 'fadeIn 0.4s ease-in-out' }}>
                  <h2 style={{ color: '#0f172a', marginBottom: '40px', textAlign: 'center' }}>
                    Đội ngũ Bác sĩ khoa <span style={{ color: '#0284c7' }}>{selectedSpecialty.name}</span>
                  </h2>

                  <div className="home-doctor-list">
                    <DoctorList specialtyId={selectedSpecialty.id} />
                  </div>

                  <div style={{ textAlign: 'center', marginTop: '50px' }}>
                    <button className="btn-back-home" onClick={() => setSelectedSpecialty(null)}>
                      Quay lại chọn chuyên khoa
                    </button>
                  </div>
                </div>
              )}
            </div>
          )}

          {isStaff && (
            <div
              style={{
                maxWidth: '800px',
                margin: '0 auto',
                textAlign: 'center',
                padding: '60px 20px',
                backgroundColor: '#f0f9ff',
                borderRadius: '16px',
                border: '1px solid #bae6fd',
              }}
            >
              <h2 style={{ color: '#0369a1', marginBottom: '16px' }}>Chào mừng {getRoleName(roleId)}!</h2>

              <p style={{ color: '#475569', marginBottom: '32px', fontSize: '16px' }}>
                Bạn đang đăng nhập với quyền điều hành. Nhấn vào các nút bên dưới để đi đến các phân hệ quản lý.
              </p>

              <div style={{ display: 'flex', justifyContent: 'center', gap: '16px', flexWrap: 'wrap' }}>
                {roleId === 'VT-01' && (
                  <>
                    <button onClick={() => navigate('/account-management')} style={actionButtonStyle}>
                      Quản lý tài khoản
                    </button>
                    <button onClick={() => navigate('/system-logs')} style={actionButtonStyle}>
                      Nhật ký hệ thống
                    </button>
                    <button onClick={() => navigate('/dashboard')} style={actionButtonStyle}>
                      Thống kê & Báo cáo
                    </button>
                  </>
                )}

                {roleId === 'VT-02' && (
                  <button onClick={() => navigate('/page-appointment-management')} style={actionButtonStyle}>
                    Quản lý lịch khám
                  </button>
                )}

                {roleId === 'VT-03' && (
                  <button onClick={() => navigate('/page-appointment-management')} style={actionButtonStyle}>
                    Quản lý tiếp đón
                  </button>
                )}
              </div>
            </div>
          )}

          {!user && <Booking />}
        </section>
      </main>

      <Footer />
    </div>
  );
}
