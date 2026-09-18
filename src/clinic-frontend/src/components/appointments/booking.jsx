import { useState } from 'react';
import { apiClient } from '../../services/api';
import Alert from '../common/alert.jsx';
import SpecialtyList from '../doctors/specialty-list';
import DoctorList from '../doctors/doctor-list';
import AvailableSlotList from './available-slot-list';
import { formatDateVN } from '../../utils/date-formatter';
import '../../css/appointments/booking.css';

import DatePicker from 'react-datepicker';
import 'react-datepicker/dist/react-datepicker.css';

export default function BookingWizard() {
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

  const [showWaitlistModal, setShowWaitlistModal] = useState(false);

  const [bookingData, setBookingData] = useState({
    specialty: null,
    doctor: null,
    date: '',
    slot: null,
    symptoms: '',
    fullName: user?.fullName || '',
    phoneNumber: user?.phoneNumber || '',
    email: user?.email || '',
    gender: user?.gender || '',
    dateOfBirth: user?.dateOfBirth ? new Date(user.dateOfBirth) : null,
    address: user?.address || '',
  });

  const handleChange = (field, value) => {
    setBookingData((prev) => ({ ...prev, [field]: value }));
  };

  const handleSpecialtyChange = (spec) => {
    handleChange('specialty', spec);
    handleChange('doctor', null);
  };

  const prevStep = () => setStep((prev) => prev - 1);

  const handleNextStep = () => {
    if (step === 3 && bookingData.slot?.isWaitlist) {
      setShowWaitlistModal(true);
    } else {
      setStep((prev) => prev + 1);
    }
  };

  const handleSubmit = async () => {
    setServerMessage(null);

    const finalFullName = bookingData.fullName.trim() || user?.fullName || user?.username;
    const finalPhone = bookingData.phoneNumber.trim() || user?.phoneNumber;

    if (!finalFullName) {
      setServerMessage({ type: 'error', text: 'Vui lòng nhập họ và tên.' });
      return;
    }

    if (!finalPhone) {
      setServerMessage({ type: 'error', text: 'Vui lòng nhập số điện thoại.' });
      return;
    }

    if (!bookingData.symptoms.trim()) {
      setServerMessage({ type: 'error', text: 'Vui lòng nhập triệu chứng.' });
      return;
    }

    try {
      setLoading(true);

      let finalDob = null;
      if (bookingData.dateOfBirth) {
        const d = new Date(bookingData.dateOfBirth);
        if (!isNaN(d.getTime())) {
          const yyyy = d.getFullYear();
          const mm = String(d.getMonth() + 1).padStart(2, '0');
          const dd = String(d.getDate()).padStart(2, '0');
          finalDob = `${yyyy}-${mm}-${dd}`;
        }
      }

      const payload = {
        doctorId: bookingData.doctor?.id,
        timeSlotId: bookingData.slot?.id || bookingData.slot,
        date: bookingData.date,
        medicalHistory: bookingData.symptoms || '',
        fullName: finalFullName,
        phoneNumber: finalPhone,
        email: user?.email || bookingData.email?.trim() || null,
        gender: user?.gender || bookingData.gender || null,
        dateOfBirth: finalDob,
        address: user?.address || bookingData.address?.trim() || null,
      };

      const response = await apiClient.post('/api/v1/appointments', payload);

      const details = response.data?.success?.details || [];
      const aptDetail = details.find((d) => d.field === 'appointmentId' || d.field === 'jobId');
      const newAptId = aptDetail?.issue;

      if (newAptId) {
        setAppointmentId(newAptId);

        // Cập nhật câu chúc mừng dựa theo trạng thái
        const isWaitlist = bookingData.slot?.isWaitlist;
        const successMsg = isWaitlist
          ? `🎉 Đăng ký vào hàng chờ thành công! Mã: ${newAptId}`
          : `🎉 Đặt lịch thành công! Mã: ${newAptId}`;

        setServerMessage({ type: 'success', text: successMsg });
        setStep(5);
      } else {
        throw new Error('Không nhận được mã phiếu từ máy chủ.');
      }
    } catch (err) {
      const errorData = err.response?.data;
      let errorMessage = 'Có lỗi xảy ra khi đặt lịch.';

      if (errorData) {
        if (errorData.error?.message) {
          errorMessage = errorData.error.message;
        } else if (errorData.Error?.Message) {
          errorMessage = errorData.Error.Message;
        } else if (errorData.errors) {
          const firstKey = Object.keys(errorData.errors)[0];
          if (firstKey && errorData.errors[firstKey].length > 0) {
            errorMessage = errorData.errors[firstKey][0];
          }
        } else if (errorData.message) {
          errorMessage = errorData.message;
        } else if (errorData.Message) {
          errorMessage = errorData.Message;
        } else if (typeof errorData === 'string') {
          errorMessage = errorData;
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
          <div className="step-content">
            <h3>Chọn chuyên khoa</h3>
            <SpecialtyList selectedSpecialty={bookingData.specialty} onSelectSpecialty={handleSpecialtyChange} />
          </div>
        );
      case 2:
        return (
          <div className="step-content">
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
          <div className="step-content">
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
          <div className="step-content">
            <h3>Thông tin bổ sung</h3>
            {/* Form code giữ nguyên không đổi... */}
            {(!user || !user.fullName || !user.phoneNumber) && (
              <div className="guest-fields">
                <p className="note">Vui lòng bổ sung thông tin liên hệ để phòng khám xác nhận:</p>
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
                <input
                  type="email"
                  placeholder="Email"
                  value={bookingData.email}
                  onChange={(e) => handleChange('email', e.target.value)}
                />

                <div className="gender-group" style={{ margin: '12px 0', display: 'flex', gap: '20px', alignItems: 'center' }}>
                  <label><strong>Giới tính:</strong></label>
                  <label style={{ cursor: 'pointer' }}>
                    <input type="radio" name="gender" value="Nam" checked={bookingData.gender === 'Nam'} onChange={(e) => handleChange('gender', e.target.value)} /> Nam
                  </label>
                  <label style={{ cursor: 'pointer' }}>
                    <input type="radio" name="gender" value="Nữ" checked={bookingData.gender === 'Nữ'} onChange={(e) => handleChange('gender', e.target.value)} /> Nữ
                  </label>
                </div>

                <div style={{ margin: '12px 0' }}>
                  <label style={{ display: 'block', marginBottom: '5px' }}><strong>Ngày sinh:</strong></label>
                  <div style={{ width: '100%' }}>
                    <DatePicker
                      selected={bookingData.dateOfBirth}
                      onChange={(date) => handleChange('dateOfBirth', date)}
                      dateFormat="dd/MM/yyyy"
                      placeholderText="dd/mm/yyyy"
                      showYearDropdown
                      showMonthDropdown
                      dropdownMode="select"
                      customInput={<input type="text" style={{ width: '100%', padding: '10px 14px', border: '1px solid #cbd5e1', borderRadius: '6px', boxSizing: 'border-box' }} />}
                    />
                  </div>
                </div>

                <input
                  type="text"
                  placeholder="Địa chỉ"
                  value={bookingData.address}
                  onChange={(e) => handleChange('address', e.target.value)}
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
          <div className="step-content success-screen" style={{ textAlign: 'center' }}>
            <div style={{ fontSize: '56px', marginBottom: '16px' }}>🎉</div>
            <h3 style={{ color: '#111827', fontSize: '24px', fontWeight: '600', marginBottom: '8px' }}>
              {bookingData.slot?.isWaitlist ? 'Đăng ký chờ thành công!' : 'Đặt lịch thành công!'}
            </h3>
            <p style={{ color: '#6b7280', fontSize: '15px', marginBottom: '16px' }}>
              {bookingData.slot?.isWaitlist
                ? 'Bạn đã được xếp vào danh sách hàng chờ. Hệ thống sẽ thông báo ngay khi có chỗ trống.'
                : 'Lịch khám của bạn đã được ghi nhận. Chúng tôi sẽ liên hệ xác nhận trong thời gian sớm nhất.'}
            </p>
            {appointmentId && (
              <p style={{ color: '#059669', fontSize: '20px', fontWeight: 'bold', marginBottom: '28px' }}>
                Mã khám: {appointmentId}
              </p>
            )}
            <button className="btn-next" style={{ padding: '12px 32px', width: 'auto', display: 'inline-block' }} onClick={() => (window.location.href = '/home')}>
              Về trang chủ
            </button>
          </div>
        );
    }
  };

  return (
    <>
      <div className="wizard-container booking-fade-in">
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

                    {/* Bổ sung nhãn hiển thị nếu đây là khung giờ chờ */}
                    {bookingData.slot?.isWaitlist && (
                      <span style={{
                        marginLeft: '8px', fontSize: '12px', background: '#fffbeb',
                        color: '#b45309', padding: '2px 8px', borderRadius: '12px',
                        border: '1px solid #fde68a', fontWeight: '600'
                      }}>
                        Hàng chờ
                      </span>
                    )}
                  </li>
                  {step === 4 && (user?.fullName || bookingData.fullName) && (
                    <li>
                      <strong>Khách:</strong> {bookingData.fullName || user?.fullName || user?.username}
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
                    onClick={handleNextStep} // Sử dụng hàm handleNextStep đã viết ở trên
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

      {/* Modal Cảnh báo Hàng chờ (Waitlist) */}
      {showWaitlistModal && (
        <div style={{
          position: 'fixed', top: 0, left: 0, right: 0, bottom: 0,
          backgroundColor: 'rgba(15, 23, 42, 0.6)', backdropFilter: 'blur(4px)',
          display: 'flex', alignItems: 'center', justifyContent: 'center', zIndex: 1000
        }}>
          <div style={{
            backgroundColor: '#fff', padding: '24px', borderRadius: '12px',
            maxWidth: '420px', width: '90%', boxShadow: '0 20px 25px -5px rgba(0, 0, 0, 0.1)'
          }}>
            <h3 style={{ marginTop: 0, color: '#b45309', display: 'flex', alignItems: 'center', gap: '8px', fontSize: '18px' }}>
              ⚠️ Khung giờ đã kín chỗ
            </h3>
            <p style={{ color: '#475569', fontSize: '15px', lineHeight: 1.6 }}>
              Khung giờ <strong>{bookingData.slot?.startTime}</strong> bạn chọn hiện đã đủ lượt đăng ký.
            </p>
            <p style={{ color: '#475569', fontSize: '15px', lineHeight: 1.6 }}>
              Nếu tiếp tục, bạn sẽ được xếp vào <strong>Danh sách chờ</strong>. Hệ thống sẽ tự động cập nhật lịch hẹn cho bạn nếu có bệnh nhân khác hủy lịch.
            </p>
            <div style={{ display: 'flex', justifyContent: 'flex-end', gap: '12px', marginTop: '24px' }}>
              <button
                onClick={() => setShowWaitlistModal(false)}
                style={{ padding: '10px 16px', border: '1px solid #cbd5e1', background: '#fff', color: '#334155', borderRadius: '6px', cursor: 'pointer', fontWeight: '500' }}
              >
                Chọn giờ khác
              </button>
              <button
                onClick={() => {
                  setShowWaitlistModal(false);
                  setStep((prev) => prev + 1);
                }}
                style={{ padding: '10px 16px', border: 'none', background: '#f59e0b', color: '#fff', borderRadius: '6px', cursor: 'pointer', fontWeight: '600' }}
              >
                Đồng ý vào Hàng chờ
              </button>
            </div>
          </div>
        </div>
      )}
    </>
  );
}