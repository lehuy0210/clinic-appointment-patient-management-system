import { useState, useEffect } from 'react';
import Navbar from '../components/common/navbar.jsx';
import Footer from '../components/common/footer.jsx';
import Alert from '../components/common/alert.jsx';
import Booking from '../components/appointments/booking.jsx';
import SpecialtyList from '../components/doctors/specialty-list.jsx';
import DoctorList from '../components/doctors/doctor-list.jsx';
import '../css/home.css';

export default function Home() {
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

  const isPatient = user?.roleId === 'VT-04';
  const [selectedSpecialty, setSelectedSpecialty] = useState(null);

  return (
    <div className="home-container">
      <Navbar />

      <main>
        {toast && (
          <div className="alert-wrapper" style={{ marginTop: '20px', display: 'flex', justifyContent: 'center' }}>
            <Alert type={toast.type} message={toast.text} onClose={() => setToast(null)} />
          </div>
        )}

        <section className="home-hero">
          <h1>Hệ thống Quản lý Phòng khám Y Tế</h1>
          <p>Giải pháp tối ưu kết nối bệnh nhân, đặt lịch khám và quản lý hồ sơ y tế chuyên nghiệp, nhanh chóng.</p>
        </section>

        <section id="main-content-section" className="home-content-section" style={{ padding: '40px 20px' }}>
          {isPatient ? (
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
                      ← Quay lại chọn chuyên khoa
                    </button>
                  </div>
                </div>
              )}
            </div>
          ) : (
            <Booking />
          )}
        </section>
      </main>

      <Footer />
    </div>
  );
}
