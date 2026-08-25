import { useState } from 'react';
import { apiClient } from '../../services/api';
import Alert from '../../components/common/alert.jsx';
import SpecialtyList from '../../components/doctors/specialty-list';
import DoctorList from '../../components/doctors/doctor-list';
import AvailableSlotList from '../../components/appointments/available-slot-list';
import { formatDateVN } from '../../utils/date-formatter';
import '../../css/appointments/booking.css';

import Navbar from '../../components/common/navbar';
import Footer from '../../components/common/footer';

export default function BookingAppointment() {
  const [user] = useState(() => {
    const savedUser = localStorage.getItem('user');
    if (savedUser && savedUser !== 'undefined') {
      try {
        return JSON.parse(savedUser);
      } catch {
        return null;
      }
    }
    return null;
  });

  const [step, setStep] = useState(1);
  const [loading, setLoading] = useState(false);
  const [serverMessage, setServerMessage] = useState(null);
  const [appointmentId, setAppointmentId] = useState('');

  const [bookingData, setBookingData] = useState({
    specialty: null,
    doctor: null,
    date: '',
    slot: null,
    symptoms: '',
    fullName: '',
    phoneNumber: '',
    email: '',
    gender: '',
    dateOfBirth: '',
    address: '',
  });

  const handleChange = (field, value) => {
    setBookingData((prev) => ({ ...prev, [field]: value }));
  };

  const handleSpecialtyChange = (spec) => {
    handleChange('specialty', spec);
    handleChange('doctor', null);
  };

  const nextStep = () => setStep((prev) => prev + 1);
  const prevStep = () => setStep((prev) => prev - 1);

  const handleSubmit = async () => {
    setServerMessage(null);

    if (!bookingData.symptoms.trim()) {
      setServerMessage({ type: 'error', text: 'Vui lòng nhập triệu chứng.' });
      return;
    }

    if (!user) {
      if (!bookingData.fullName.trim() || !bookingData.phoneNumber.trim()) {
        setServerMessage({ type: 'error', text: 'Khách vui lòng nhập đủ họ tên và số điện thoại.' });
        return;
      }
    }

    try {
      setLoading(true);

      const username = user?.username || user?.fullName || 'khachhang';
      const finalFullName = user ? user.fullName || username : bookingData.fullName?.trim();
      const finalPhone = user ? user.phoneNumber || '0900000000' : bookingData.phoneNumber?.trim();
      const finalEmail = user ? user.email || `${username}@gmail.com` : bookingData.email?.trim() || null;
      const finalDob = user ? user.dateOfBirth || '2000-01-01' : bookingData.dateOfBirth || '2000-01-01';

      const payload = {
        doctorId: bookingData.doctor?.id,
        timeSlotId: bookingData.slot?.id || bookingData.slot,
        date: bookingData.date,
        medicalHistory: bookingData.symptoms || '',
        fullName: finalFullName,
        phoneNumber: finalPhone,
        email: finalEmail,
        gender: user ? user.gender || 'Nam' : bookingData.gender || 'Nam',
        dateOfBirth: finalDob,
        address: user ? user.address || 'Ho Chi Minh' : bookingData.address?.trim() || 'Ho Chi Minh',
      };

      const response = await apiClient.post('/api/v1/appointments', payload);

      const newAptId = response.data.success.details[0].issue;

      setAppointmentId(newAptId);
      setServerMessage({ type: 'success', text: `🎉 Đặt lịch thành công! Mã: ${newAptId}` });
      setStep(5);
    } catch (err) {
      const errorData = err.response?.data;
      let errorMessage = 'Có lỗi xảy ra khi đặt lịch.';

      if (errorData) {
        if (errorData.error?.message) {
          errorMessage = errorData.error.message;
        } else if (errorData.Error?.Message) {
          errorMessage = errorData.Error.Message;
        } else if (errorData.message) {
          errorMessage = errorData.message;
        } else if (errorData.Message) {
          errorMessage = errorData.Message;
        }
      }

      setServerMessage({ type: 'error', text: errorMessage });
    } finally {
      setLoading(false);
    }
  };

  const renderStepContent = () => {
    switch (step) {
      case 1:
        return (
          <div className="step-content step-animated-wrapper">
            <h3>Chọn chuyên khoa</h3>
            <div className="booking-specialty-wrapper">
              <SpecialtyList selectedSpecialty={bookingData.specialty} onSelectSpecialty={handleSpecialtyChange} />
            </div>
          </div>
        );
      case 2:
        return (
          <div className="step-content step-animated-wrapper">
            <h3>Chọn bác sĩ</h3>
            <DoctorList
              specialtyId={bookingData.specialty?.id}
              selectedDoctor={bookingData.doctor}
              onSelectDoctor={(doc) => handleChange('doctor', doc)}
            />
          </div>
        );
      case 3:
        return (
          <div className="step-content step-animated-wrapper">
            <h3>Chọn thời gian khám</h3>
            <AvailableSlotList
              doctorId={bookingData.doctor?.id}
              selectedDate={bookingData.date}
              onSelectDate={(date) => handleChange('date', date)}
              selectedSlot={bookingData.slot}
              onSelectSlot={(slot) => handleChange('slot', slot)}
            />
          </div>
        );
      case 4:
        return (
          <div className="step-content step-animated-wrapper">
            <h3>Thông tin bổ sung</h3>

            {!user && (
              <div className="guest-fields">
                <p className="note">Vui lòng để lại thông tin liên hệ để phòng khám xác nhận:</p>
                <input
                  type="text"
                  placeholder="Họ và tên"
                  value={bookingData.fullName}
                  onChange={(e) => handleChange('fullName', e.target.value)}
                />
                <input
                  type="text"
                  placeholder="Số điện thoại"
                  value={bookingData.phoneNumber}
                  onChange={(e) => handleChange('phoneNumber', e.target.value)}
                />
              </div>
            )}

            <label>Nội dung</label>
            <textarea
              rows="5"
              placeholder="Triệu chứng, thuốc đang dùng, tiền sử..."
              value={bookingData.symptoms}
              onChange={(e) => handleChange('symptoms', e.target.value)}
            />
          </div>
        );
      default:
        return (
          <div
            className="step-content step-animated-wrapper"
            style={{ textAlign: 'center', padding: '40px 20px', width: '100%' }}
          >
            <div style={{ fontSize: '56px', marginBottom: '16px' }}>🎉</div>
            <h3 style={{ color: '#111827', fontSize: '24px', fontWeight: '600', marginBottom: '8px' }}>
              Đặt lịch thành công!
            </h3>
            <p style={{ color: '#6b7280', fontSize: '15px', marginBottom: '16px' }}>
              Lịch khám của bạn đã được ghi nhận. Chúng tôi sẽ liên hệ xác nhận trong thời gian sớm nhất.
            </p>
            {appointmentId && (
              <p style={{ color: '#059669', fontSize: '20px', fontWeight: 'bold', marginBottom: '28px' }}>
                Mã phiếu: {appointmentId}
              </p>
            )}
            <button
              className="btn-confirm"
              style={{
                padding: '12px 32px',
                width: 'auto',
                display: 'inline-block',
                fontSize: '15px',
                cursor: 'pointer',
              }}
              onClick={() => (window.location.href = '/home')}
            >
              Về trang chủ
            </button>
          </div>
        );
    }
  };

  return (
    <div
      className="page-layout"
      style={{ backgroundColor: '#f9fafb', minHeight: '100vh', display: 'flex', flexDirection: 'column' }}
    >
      <Navbar />

      <main
        style={{
          flex: 1,
          padding: '40px 20px',
          display: 'flex',
          justifyContent: 'center',
          alignItems: 'center',
          width: '100%',
        }}
      >
        <div className="wizard-container booking-fade-in" style={{ width: '100%', maxWidth: '900px' }}>
          <div className="wizard-header">
            <h2>Clinic Booking</h2>
          </div>

          {serverMessage && (
            <Alert type={serverMessage.type} message={serverMessage.text} onClose={() => setServerMessage(null)} />
          )}

          <div className="wizard-body">
            <div className="wizard-left-panel" style={{ flex: step === 5 ? '1 1 100%' : undefined }}>
              {renderStepContent()}
            </div>

            {step < 5 && (
              <div className="wizard-right-panel">
                <div className="summary-box">
                  <h4>Thông tin đặt</h4>
                  <ul>
                    <li>
                      <strong>Chuyên khoa:</strong> {bookingData.specialty?.name || '...'}
                    </li>
                    <li>
                      <strong>Bác sĩ:</strong> {bookingData.doctor?.fullName || '...'}
                    </li>
                    <li>
                      <strong>Ngày khám:</strong> {bookingData.date ? formatDateVN(bookingData.date) : '...'}
                    </li>
                    <li>
                      <strong>Giờ khám:</strong> {bookingData.slot?.startTime || '...'}
                    </li>
                    {step === 4 && (user?.username || user?.fullName || bookingData.fullName) && (
                      <li>
                        <strong>Khách:</strong> {user ? user.fullName || user.username : bookingData.fullName}
                      </li>
                    )}
                  </ul>
                </div>

                <div className="step-actions">
                  {step > 1 && (
                    <button className="btn-back" onClick={prevStep} disabled={loading}>
                      Quay lại
                    </button>
                  )}

                  {step < 4 ? (
                    <button
                      className="btn-next"
                      onClick={nextStep}
                      disabled={
                        (step === 1 && !bookingData.specialty) ||
                        (step === 2 && !bookingData.doctor) ||
                        (step === 3 && (!bookingData.date || !bookingData.slot))
                      }
                    >
                      Tiếp tục
                    </button>
                  ) : (
                    <button className="btn-confirm" onClick={handleSubmit} disabled={loading}>
                      {loading ? 'Đang xử lý...' : 'Xác nhận'}
                    </button>
                  )}
                </div>
              </div>
            )}
          </div>
        </div>
      </main>

      <Footer />
    </div>
  );
}
