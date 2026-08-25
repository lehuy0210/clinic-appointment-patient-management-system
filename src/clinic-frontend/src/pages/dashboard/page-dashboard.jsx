import DashboardComponent from '../../components/dashboard/component-dashboard';
import Navbar from '../../components/common/navbar.jsx'; 
import Footer from '../../components/common/footer.jsx';

export default function DashboardPage() {
  return (
    <div className="dashboard-page-wrapper" style={{ display: 'flex', flexDirection: 'column', minHeight: '100vh' }}>
      <Navbar />

      <main style={{ flex: 1 }}>
        <DashboardComponent />
      </main>

      <Footer />
    </div>
  );
}
