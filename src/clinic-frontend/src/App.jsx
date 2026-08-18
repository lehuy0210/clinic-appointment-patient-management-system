import { BrowserRouter, Routes, Route } from 'react-router-dom';

import Home from './pages/home';
import Login from './pages/auth/login';
import Register from './pages/auth/register';
import CreatePatientRecord from './pages/patients/create-patient-record';

export default function App() {
  return (
    <BrowserRouter>
      <Routes>
        <Route path="/" element={<Home />} />
        <Route path="/home" element={<Home />} />
        <Route path="/login" element={<Login />} />
        <Route path="/register" element={<Register />} />
        <Route path="/create-patient-record" element={<CreatePatientRecord />} />
      </Routes>
    </BrowserRouter>
  );
}
