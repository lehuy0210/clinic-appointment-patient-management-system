import Navbar from '../../components/common/navbar';
import Footer from '../../components/common/footer';
import ExaminationFormsList from '../../components/examination/component-examination-forms';

export default function PageExaminationForms() {
  return (
    <div className="page-container" style={{ display: 'flex', flexDirection: 'column', minHeight: '100vh' }}>
      <Navbar />

      <main className="main-content" style={{ flex: 1, padding: '32px 20px', backgroundColor: '#f8fafc' }}>
        <ExaminationFormsList />
      </main>

      <Footer />
    </div>
  );
}
