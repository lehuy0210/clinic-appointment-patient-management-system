import Navbar from '../../components/common/navbar';
import Footer from '../../components/common/footer';
import AccountManagement from '../../components/management/management-account-form';

export default function PageManagementAccount() {
  return (
    <div style={{ display: 'flex', flexDirection: 'column', minHeight: '100vh', backgroundColor: '#f8fafc' }}>
      <Navbar />

      <main
        style={{
          flex: 1,
          padding: '40px 20px',
          maxWidth: '1250px',
          margin: '0 auto',
          width: '100%',
          boxSizing: 'border-box',
        }}
      >
        <AccountManagement />
      </main>

      <Footer />
    </div>
  );
}
