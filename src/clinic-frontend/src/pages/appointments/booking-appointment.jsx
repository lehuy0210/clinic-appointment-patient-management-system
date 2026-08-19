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
      return JSON.parse(savedUser);
    }
    return null;
  });

  const [step, setStep] = useState(1);
  const [loading, setLoading] = useState(false);
  const [serverMessage, setServerMessage] = useState(null);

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

      const payload = {
        doctorId: bookingData.doctor?.id,
        timeSlotId: bookingData.slot?.id || bookingData.slot,
        date: bookingData.date,
        medicalHistory: bookingData.symptoms || '',
        fullName: user ? user.fullName : bookingData.fullName?.trim() || null,
        phoneNumber: user ? user.phoneNumber : bookingData.phoneNumber?.trim() || null,
        email: user ? user.email : bookingData.email?.trim() || null,
        gender: user ? user.gender : bookingData.gender || null,
        dateOfBirth: bookingData.dateOfBirth ? bookingData.dateOfBirth : null,
        address: user ? user.address : bookingData.address?.trim() || null,
      };

      const response = await apiClient.post('/api/v1/appointments', payload);
      setServerMessage({ type: 'success', text: `Đặt lịch thành công! Mã: ${response.data.success.details[0].issue}` });
      setStep(5);
    } catch (err) {
      setServerMessage({ type: 'error', text: err.response?.data?.message || 'Có lỗi xảy ra.' });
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
            <div className="step-actions">
              <button className="btn-next" onClick={nextStep} disabled={!bookingData.specialty}>
                Tiếp tục
              </button>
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
            <div className="step-actions">
              <button className="btn-back" onClick={prevStep}>
                Quay lại
              </button>
              <button className="btn-next" onClick={nextStep} disabled={!bookingData.doctor}>
                Tiếp tục
              </button>
            </div>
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
            <div className="step-actions">
              <button className="btn-back" onClick={prevStep}>
                Quay lại
              </button>
              <button className="btn-next" onClick={nextStep} disabled={!bookingData.date || !bookingData.slot}>
                Tiếp tục
              </button>
            </div>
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
            <div className="step-actions">
              <button className="btn-back" onClick={prevStep}>
                Quay lại
              </button>
              <button className="btn-confirm" onClick={handleSubmit} disabled={loading}>
                {loading ? 'Đang xử lý...' : 'Xác nhận'}
              </button>
            </div>
          </div>
        );
      default:
        return (
          <div className="step-content success-screen step-animated-wrapper">
            <h3>🎉 Chúc mừng!</h3>
            <p>Bạn đã đặt lịch khám thành công.</p>
            <button className="btn-next" style={{ marginTop: '20px' }} onClick={() => (window.location.href = '/home')}>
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

      {/* 👇 Đã thêm alignItems: 'center' để căn giữa tuyệt đối theo chiều ngang */}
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
        {/* 👇 Đã xóa bỏ style margin: '0' để nhường quyền căn giữa cho CSS */}
        <div className="wizard-container booking-fade-in" style={{ width: '100%', maxWidth: '900px' }}>
          <div className="wizard-header">
            <h2>Clinic Booking</h2>
          </div>

          {serverMessage && (
            <Alert type={serverMessage.type} message={serverMessage.text} onClose={() => setServerMessage(null)} />
          )}

          <div className="wizard-body">
            <div className="wizard-left-panel">{renderStepContent()}</div>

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
              </div>
            )}
          </div>
        </div>
      </main>

      <Footer />
    </div>
  );
}
