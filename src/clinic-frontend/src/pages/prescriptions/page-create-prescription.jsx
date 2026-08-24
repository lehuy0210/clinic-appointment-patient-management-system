import Navbar from '../../components/common/navbar';
import Footer from '../../components/common/footer';
import CreatePrescriptionComponent from '../../components/prescriptions/component-create-prescription';

export default function PageCreatePrescription() {
  return (
    <div
      className="page-layout"
      style={{ display: 'flex', flexDirection: 'column', minHeight: '100vh', backgroundColor: '#f8fafc' }}
    >
      <Navbar />
      <main style={{ flex: 1, padding: '40px 20px', display: 'flex', justifyContent: 'center' }}>
        <CreatePrescriptionComponent />
      </main>
      <Footer />
    </div>
  );
}
