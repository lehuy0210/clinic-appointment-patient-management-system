import { useState, useEffect } from 'react';
import Navbar from '../components/common/navbar';
import Footer from '../components/common/footer';
import Alert from '../components/common/alert.jsx';
import '../css/home.css';

export default function Home() {
  const [toast, setToast] = useState(() => {
    const msg = sessionStorage.getItem('toastMessage');
    if (msg) {
      try {
        sessionStorage.removeItem('toastMessage');
        return JSON.parse(msg);
      } catch (e) {
        console.error("Lỗi đọc toast:", e);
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

  return (
    <div className="home-container">
      <Navbar />

      <main>
        {toast && (
          <div className="alert-wrapper" style={{ marginTop: '20px', display: 'flex', justifyContent: 'center' }}>
            <Alert
              type={toast.type}
              message={toast.text}
              onClose={() => setToast(null)}
            />
          </div>
        )}

        <section className="home-hero">
          <h1>Hệ thống Quản lý Phòng khám Y Tế</h1>
          <p>
            Giải pháp tối ưu kết nối bệnh nhân, đặt lịch khám và quản lý hồ sơ y
            tế chuyên nghiệp, nhanh chóng.
          </p>
        </section>
      </main>

      <Footer />
    </div>
  );
}