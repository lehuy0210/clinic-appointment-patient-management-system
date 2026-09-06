import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { apiClient } from '../../services/api';
import Alert from '../../components/common/alert.jsx';

import DatePicker from 'react-datepicker';
import 'react-datepicker/dist/react-datepicker.css';
import '../../css/patients/create-patient-record.css';

export default function CreatePatientRecord() {
  const [form, setForm] = useState({
    fullName: '',
    phoneNumber: '',
    email: '',
    gender: '',
    dateOfBirth: null,
    address: '',
    medicalHistory: '',
    allergies: '',
  });

  const [errors, setErrors] = useState({});
  const [loading, setLoading] = useState(false);
  const [serverMessage, setServerMessage] = useState(null);
  const [showConfirmModal, setShowConfirmModal] = useState(false);

  const navigate = useNavigate();

  const handleChange = (e) => {
    const { name, value } = e.target;

    if (name === 'phoneNumber') {
      const numericValue = value.replace(/\D/g, '');
      setForm((prev) => ({ ...prev, [name]: numericValue }));
    } else {
      setForm((prev) => ({ ...prev, [name]: value }));
    }

    if (errors[name]) setErrors((prev) => ({ ...prev, [name]: null }));
  };

  const handleDateChange = (date) => {
    setForm((prev) => ({ ...prev, dateOfBirth: date }));
    if (errors.dateOfBirth) setErrors((prev) => ({ ...prev, dateOfBirth: null }));
  };

  const validate = () => {
    const newErrors = {};

    if (!form.fullName.trim()) {
      newErrors.fullName = 'Vui lòng nhập họ và tên';
    }

    const phoneRegex = /^[0-9]{10,15}$/;
    if (!form.phoneNumber.trim()) {
      newErrors.phoneNumber = 'Vui lòng nhập số điện thoại';
    } else if (!phoneRegex.test(form.phoneNumber.trim())) {
      newErrors.phoneNumber = 'Số điện thoại phải từ 10 đến 15 chữ số';
    }

    const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
    if (!form.email.trim()) {
      newErrors.email = 'Vui lòng nhập email';
    } else if (!emailRegex.test(form.email.trim())) {
      newErrors.email = 'Email không đúng định dạng';
    }

    if (!form.gender) {
      newErrors.gender = 'Vui lòng chọn giới tính';
    }

    if (!form.dateOfBirth) {
      newErrors.dateOfBirth = 'Vui lòng chọn ngày sinh';
    }

    if (!form.address.trim()) {
      newErrors.address = 'Vui lòng nhập địa chỉ';
    }

    return newErrors;
  };

  const handlePreSubmit = (e) => {
    e.preventDefault();
    setServerMessage(null);

    const newErrors = validate();
    if (Object.keys(newErrors).length > 0) {
      setErrors(newErrors);
      return;
    }

    setShowConfirmModal(true);
  };

  const handleConfirmedSubmit = async () => {
    setShowConfirmModal(false);

    try {
      setLoading(true);

      let formattedDate = '';
      if (form.dateOfBirth instanceof Date && !isNaN(form.dateOfBirth)) {
        const year = form.dateOfBirth.getFullYear();
        const month = String(form.dateOfBirth.getMonth() + 1).padStart(2, '0');
        const day = String(form.dateOfBirth.getDate()).padStart(2, '0');
        formattedDate = `${year}-${month}-${day}`;
      }

      const payload = {
        ...form,
        dateOfBirth: formattedDate,
      };

      const saveResponse = await apiClient.put('/api/v1/patients', payload);
      const saveResData = saveResponse.data;
      const saveMessage = saveResData?.success?.message || 'Lưu thông tin thành công';

      const createResponse = await apiClient.post('/api/v1/patients', {
        isActive: true,
      });
      const createResData = createResponse.data;
      const createMessage = createResData?.success?.message || 'Tạo hồ sơ khám thành công';

      sessionStorage.setItem(
        'toastMessage',
        JSON.stringify({
          type: 'success',
          text: `${saveMessage} & ${createMessage}!`,
        })
      );

      navigate('/home');
    } catch (err) {
      const errorData = err.response?.data;
      const apiErrorMessage =
        errorData?.error?.message || errorData?.message || 'Đã xảy ra lỗi khi tạo hồ sơ. Vui lòng thử lại.';

      setServerMessage({
        type: 'error',
        text: typeof apiErrorMessage === 'string' ? apiErrorMessage : 'Lỗi kết nối máy chủ.',
      });
    } finally {
      setLoading(false);
    }
  };

  const getDisplayDate = () => {
    if (!form.dateOfBirth) return 'Chưa cập nhật';
    if (form.dateOfBirth instanceof Date && !isNaN(form.dateOfBirth)) {
      const year = form.dateOfBirth.getFullYear();
      const month = String(form.dateOfBirth.getMonth() + 1).padStart(2, '0');
      const day = String(form.dateOfBirth.getDate()).padStart(2, '0');
      return `${day}/${month}/${year}`;
    }
    return form.dateOfBirth;
  };

  return (
    <div className="profile-container">
      <div className="profile-card">
        <h2>Tạo hồ sơ bệnh nhân</h2>
        <p>Vui lòng cập nhật đầy đủ thông tin y tế</p>

        <Alert
          type={serverMessage?.type || 'error'}
          message={serverMessage?.text}
          onClose={() => setServerMessage(null)}
        />

        <form onSubmit={handlePreSubmit} noValidate>
          <div className="form-group">
            <label>Họ và tên(*)</label>
            <input
              type="text"
              name="fullName"
              className={`form-input ${errors.fullName ? 'input-error' : ''}`}
              value={form.fullName}
              onChange={handleChange}
              placeholder="Nhập họ và tên"
            />
            {errors.fullName && <span className="error-text">{errors.fullName}</span>}
          </div>

          <div className="form-row">
            <div className="form-group">
              <label>Số điện thoại(*)</label>
              <input
                type="text"
                name="phoneNumber"
                className={`form-input ${errors.phoneNumber ? 'input-error' : ''}`}
                value={form.phoneNumber}
                onChange={handleChange}
                placeholder="Nhập số điện thoại"
              />
              {errors.phoneNumber && <span className="error-text">{errors.phoneNumber}</span>}
            </div>
            <div className="form-group">
              <label>Email(*)</label>
              <input
                type="text"
                name="email"
                className={`form-input ${errors.email ? 'input-error' : ''}`}
                value={form.email}
                onChange={handleChange}
                placeholder="Nhập email"
              />
              {errors.email && <span className="error-text">{errors.email}</span>}
            </div>
          </div>

          <div className="form-row">
            <div className="form-group">
              <label>Giới tính(*)</label>
              <div className="gender-options" style={{ display: 'flex', gap: '24px', marginTop: '10px' }}>
                <label
                  style={{ display: 'flex', alignItems: 'center', gap: '8px', cursor: 'pointer', fontWeight: 'normal' }}
                >
                  <input
                    type="radio"
                    name="gender"
                    value="Nam"
                    checked={form.gender === 'Nam'}
                    onChange={handleChange}
                    style={{ accentColor: '#10b981', transform: 'scale(1.2)' }}
                  />
                  Nam
                </label>
                <label
                  style={{ display: 'flex', alignItems: 'center', gap: '8px', cursor: 'pointer', fontWeight: 'normal' }}
                >
                  <input
                    type="radio"
                    name="gender"
                    value="Nữ"
                    checked={form.gender === 'Nữ'}
                    onChange={handleChange}
                    style={{ accentColor: '#10b981', transform: 'scale(1.2)' }}
                  />
                  Nữ
                </label>
              </div>
              {errors.gender && (
                <span className="error-text" style={{ display: 'block', marginTop: '6px' }}>
                  {errors.gender}
                </span>
              )}
            </div>

            <div className="form-group">
              <label>Ngày sinh(*)</label>
              <DatePicker
                selected={form.dateOfBirth}
                onChange={handleDateChange}
                dateFormat="dd/MM/yyyy"
                className={`form-input ${errors.dateOfBirth ? 'input-error' : ''}`}
                placeholderText="dd/mm/yyyy"
                showYearDropdown
                scrollableYearDropdown
                yearDropdownItemNumber={100}
                maxDate={new Date()}
              />
              {errors.dateOfBirth && (
                <span className="error-text" style={{ display: 'block', marginTop: '6px' }}>
                  {errors.dateOfBirth}
                </span>
              )}
            </div>
          </div>

          <div className="form-group">
            <label>Địa chỉ(*)</label>
            <input
              type="text"
              name="address"
              className={`form-input ${errors.address ? 'input-error' : ''}`}
              value={form.address}
              onChange={handleChange}
              placeholder="Nhập địa chỉ"
            />
            {errors.address && <span className="error-text">{errors.address}</span>}
          </div>

          <div className="form-group">
            <label>Tiền sử bệnh</label>
            <textarea
              name="medicalHistory"
              className="form-input"
              value={form.medicalHistory}
              onChange={handleChange}
              placeholder="Nhập tiền sử bệnh. Không có thì để trống"
              rows="3"
            />
          </div>

          <div className="form-group">
            <label>Dị ứng thuốc / thức ăn</label>
            <input
              type="text"
              name="allergies"
              className="form-input"
              value={form.allergies}
              onChange={handleChange}
              placeholder="Nhập thông tin dị ứng. Không có thì để trống"
            />
          </div>

          <button type="submit" className="auth-button" disabled={loading}>
            {loading ? 'Đang xử lý...' : 'Lưu thông tin'}
          </button>
        </form>
      </div>

      {showConfirmModal && (
        <div className="modal-overlay">
          <div className="modal-content">
            <h3>Xác nhận thông tin hồ sơ</h3>
            <p className="modal-warning-text">
              "Kiểm tra lại thông tin lần nữa. Nếu đúng thì bấm xác nhận để tạo hồ sơ"
            </p>

            <div className="modal-preview-info">
              <p>
                <strong>Họ tên:</strong> {form.fullName}
              </p>
              <p>
                <strong>Số điện thoại:</strong> {form.phoneNumber}
              </p>
              <p>
                <strong>Email:</strong> {form.email}
              </p>
              <p>
                <strong>Giới tính:</strong> {form.gender}
              </p>
              <p>
                <strong>Ngày sinh:</strong> {getDisplayDate()}
              </p>
              <p>
                <strong>Địa chỉ:</strong> {form.address}
              </p>
              <p>
                <strong>Tiền sử bệnh:</strong> {form.medicalHistory || 'Không có'}
              </p>
              <p>
                <strong>Dị ứng:</strong> {form.allergies || 'Không có'}
              </p>
            </div>

            <div className="modal-actions">
              <button className="btn-secondary" onClick={() => setShowConfirmModal(false)}>
                Quay lại
              </button>
              <button className="btn-primary" onClick={handleConfirmedSubmit}>
                Xác nhận
              </button>
            </div>
          </div>
        </div>
      )}
    </div>
  );
}
