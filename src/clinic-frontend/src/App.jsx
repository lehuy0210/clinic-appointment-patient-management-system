import { BrowserRouter, Routes, Route } from 'react-router-dom';

import Home from './pages/Home.jsx';
import Login from './pages/auth/login';
import Register from './pages/auth/register';
import CreatePatientRecord from './pages/patients/create-patient-record';
import BookingAppointment from './pages/appointments/booking-appointment';
import PatientRecordDetail from './pages/patients/get-patient-record-detail';
import AppointmentManagementPage from './pages/management/page-appointment-management';
import PageRegisterSchedule from './pages/work-schedule/page-register-schedule';
import PageExaminationForms from './pages/examination/page-examination-forms';
import PagePatientAppointments from './pages/appointments/page-patient-appointments';
import PageCreateExamination from './pages/examination/page-create-examination';
import PageCreatePrescription from './pages/prescriptions/page-create-prescription';
import PageAccountManagement from './pages/management/page-management-account';
import SystemLogsPage from './pages/management/page-system-logs';
import PrintPrescription from './components/prescriptions/component-print-prescription';
import DashboardPage from './pages/dashboard/page-dashboard';
export default function App() {
  return (
    <BrowserRouter>
      <Routes>
        <Route path="/" element={<Home />} />
        <Route path="/home" element={<Home />} />

        <Route path="/booking-appointment" element={<BookingAppointment />} />
        <Route path="/page-appointment-management" element={<AppointmentManagementPage />} />
        <Route path="/examination-forms" element={<PageExaminationForms />} />
        <Route path="/patient-appointments" element={<PagePatientAppointments />} />
        <Route path="/create-examination" element={<PageCreateExamination />} />
        <Route path="/create-prescription" element={<PageCreatePrescription />} />

        <Route path="/login" element={<Login />} />
        <Route path="/register" element={<Register />} />
        <Route path="/create-patient-record" element={<CreatePatientRecord />} />

        <Route path="/patient-record/:id?" element={<PatientRecordDetail />} />

        <Route path="/register-schedule" element={<PageRegisterSchedule />} />
        <Route path="/account-management" element={<PageAccountManagement />} />
        <Route path="/system-logs" element={<SystemLogsPage />} />

        <Route path="/print-prescription" element={<PrintPrescription />} />
        <Route path="/dashboard" element={<DashboardPage />} />

        <Route
          path="*"
          element={
            <div style={{ textAlign: 'center', padding: '100px' }}>
              <h2>404 - Không tìm thấy trang</h2>
            </div>
          }
        />
      </Routes>
    </BrowserRouter>
  );
}
