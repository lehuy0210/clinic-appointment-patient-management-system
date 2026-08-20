import { BrowserRouter, Routes, Route } from 'react-router-dom';

import Home from './pages/home';
import Login from './pages/auth/login';
import Register from './pages/auth/register';
import CreatePatientRecord from './pages/patients/create-patient-record';
import BookingAppointment from './pages/appointments/booking-appointment';
import PatientRecordDetail from './pages/patients/get-patient-record-detail';
import AppointmentManagementPage from './pages/management/page-appointment-management';
import PageRegisterSchedule from './pages/work-schedule/page-register-schedule';

export default function App() {
  return (
    <BrowserRouter>
      <Routes>
        <Route path="/" element={<Home />} />
        <Route path="/home" element={<Home />} />

        <Route path="/booking-appointment" element={<BookingAppointment />} />
        <Route path="/page-appointment-management" element={<AppointmentManagementPage />} />

        <Route path="/login" element={<Login />} />
        <Route path="/register" element={<Register />} />
        <Route path="/create-patient-record" element={<CreatePatientRecord />} />
        <Route path="/patient-record/:id?" element={<PatientRecordDetail />} />
        <Route path="/register-schedule" element={<PageRegisterSchedule />} />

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
