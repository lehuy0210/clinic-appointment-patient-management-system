import { useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import Navbar from '../../components/common/navbar';
import Footer from '../../components/common/footer';
import SystemLogList from '../../components/management/system-log-list';

export default function SystemLogsPage() {
  const navigate = useNavigate();

  useEffect(() => {
    const userStr = localStorage.getItem('user');
    let userObj = null;
    if (userStr && userStr !== 'undefined') {
      try {
        userObj = JSON.parse(userStr);
      } catch (e) {
        console.error('Lỗi parse user:', e);
      }
    }

    const roleId = localStorage.getItem('roleId') || userObj?.roleId;

    if (!userObj || roleId !== 'VT-01') {
      navigate('/login');
    }
  }, [navigate]);

  return (
    <div style={{ backgroundColor: '#f9fafb', minHeight: '100vh', display: 'flex', flexDirection: 'column' }}>
      <Navbar />

      <main style={{ flex: 1, padding: '40px 20px', maxWidth: '1200px', margin: '0 auto', width: '100%' }}>
        <SystemLogList />
      </main>

      <Footer />
    </div>
  );
}
