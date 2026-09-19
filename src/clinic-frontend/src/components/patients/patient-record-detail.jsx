import { useState } from 'react';
import DatePicker, { registerLocale } from 'react-datepicker';
import vi from 'date-fns/locale/vi';
import 'react-datepicker/dist/react-datepicker.css';
import Alert from '../common/alert';
import '../../css/patients/get-patient-record-detail.css';
import { formatDateVN, formatDateForAPI } from '../../utils/date-formatter';
import { apiClient } from '../../services/api';

registerLocale('vi', vi);

export default function PatientRecordDetail({ record }) {
  const [isEditing, setIsEditing] = useState(false);
  const [loading, setLoading] = useState(false);
  const [alertInfo, setAlertInfo] = useState({ type: 'success', message: '' });

  const [formData, setFormData] = useState(() => {
    let normalizedDate = '';
    if (record?.dateOfBirth) {
      const dateOnly = record.dateOfBirth.split('T')[0];
      normalizedDate = dateOnly.replace(/\//g, '-');
    }

    return {
      id: record?.id || '',
      patientId: record?.patientId || '',
      recordId: record?.recordId || '',
      fullName: record?.fullName || '',
      gender: record?.gender || '',
      dateOfBirth: normalizedDate,
      phoneNumber: record?.phoneNumber || '',
      email: record?.email || '',
      address: record?.address || '',
      medicalHistory: record?.medicalHistory || '',
      allergies: record?.allergies || '',
    };
  });

  const handleChange = (e) => {
    const { name, value } = e.target;
    setFormData((prev) => ({ ...prev, [name]: value }));
  };

  const handleSave = async () => {
    try {
      setLoading(true);

      const payload = {
        ...formData,
      };

      const apiUrl = formData.id ? `/api/v1/patients/${formData.id}` : '/api/v1/patients';

      const response = await apiClient.put(apiUrl, payload);
      const successMsg = response.data?.success?.message || 'Lưu thông tin thành công!';

      setAlertInfo({ type: 'success', message: successMsg });
      setIsEditing(false);

      setTimeout(() => {
        window.location.reload();
      }, 1000);
    } catch (err) {
      let errorMsg = 'Không thể lưu thông tin. Vui lòng thử lại.';

      if (err.response?.data?.errors) {
        const firstErrorKey = Object.keys(err.response.data.errors)[0];
        errorMsg = err.response.data.errors[firstErrorKey][0];
      } else if (err.response?.data?.message) {
        errorMsg = err.response.data.message;
      } else if (typeof err.response?.data === 'string') {
        errorMsg = err.response.data;
      }

      setAlertInfo({ type: 'error', message: errorMsg });
    } finally {
      setLoading(false);
    }
  };

  return (
    <>
      <Alert
        type={alertInfo.type}
        message={alertInfo.message}
        onClose={() => setAlertInfo((prev) => ({ ...prev, message: '' }))}
      />

      <div className="pr-page-wrapper">
        <div className="pr-profile">
          <div className="pr-avatar">
            <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="1.5">
              <path
                strokeLinecap="round"
                strokeLinejoin="round"
                d="M15.75 6a3.75 3.75 0 11-7.5 0 3.75 3.75 0 017.5 0zM4.501 20.118a7.5 7.5 0 0114.998 0A17.933 17.933 0 0112 21.75c-2.676 0-5.216-.584-7.499-1.632z"
              />
            </svg>
          </div>
          <div className="pr-profile-info">
            <h2>{record.fullName || 'Chưa cập nhật'}</h2>
            <p>Thông tin cơ bản</p>
          </div>
        </div>

        <div className="pr-grid">
          <div className="pr-field">
            <label>Họ và tên</label>
            {isEditing ? (
              <input
                type="text"
                name="fullName"
                value={formData.fullName}
                onChange={handleChange}
                className="pr-input"
              />
            ) : (
              <span>{record.fullName || '—'}</span>
            )}
          </div>

          <div className="pr-field">
            <label>Giới tính</label>
            {isEditing ? (
              <select name="gender" value={formData.gender} onChange={handleChange} className="pr-input">
                <option value="Nam">Nam</option>
                <option value="Nữ">Nữ</option>
              </select>
            ) : (
              <span>{record.gender || '—'}</span>
            )}
          </div>

          <div className="pr-field">
            <label>Ngày sinh</label>
            {isEditing ? (
              <DatePicker
                selected={formData.dateOfBirth ? new Date(formData.dateOfBirth) : null}
                onChange={(date) => {
                  const formatted = formatDateForAPI(date);
                  setFormData((prev) => ({ ...prev, dateOfBirth: formatted }));
                }}
                dateFormat="dd/MM/yyyy"
                locale="vi"
                className="pr-input"
                placeholderText="dd/MM/yyyy"
                maxDate={new Date()}
                showYearDropdown
                dropdownMode="select"
              />
            ) : (
              <span>{record.dateOfBirth ? formatDateVN(record.dateOfBirth) : '—'}</span>
            )}
          </div>

          <div className="pr-field">
            <label>Điện thoại</label>
            {isEditing ? (
              <input
                type="text"
                name="phoneNumber"
                value={formData.phoneNumber}
                onChange={handleChange}
                className="pr-input"
              />
            ) : (
              <span>{record.phoneNumber || '—'}</span>
            )}
          </div>

          <div className="pr-field email-field">
            <label>Email</label>
            {isEditing ? (
              <input type="email" name="email" value={formData.email} onChange={handleChange} className="pr-input" />
            ) : (
              <span>{record.email || '—'}</span>
            )}
          </div>

          <div className="pr-field address-field">
            <label>Địa chỉ</label>
            {isEditing ? (
              <input type="text" name="address" value={formData.address} onChange={handleChange} className="pr-input" />
            ) : (
              <span>{record.address || '—'}</span>
            )}
          </div>

          <div className="pr-field full-field">
            <label>Tiền sử bệnh</label>
            {isEditing ? (
              <textarea
                name="medicalHistory"
                value={formData.medicalHistory}
                onChange={handleChange}
                className="pr-textarea"
                rows="3"
              />
            ) : (
              <span>{record.medicalHistory || 'Không có'}</span>
            )}
          </div>

          <div className="pr-field full-field">
            <label>Dị ứng</label>
            {isEditing ? (
              <textarea
                name="allergies"
                value={formData.allergies}
                onChange={handleChange}
                className="pr-textarea"
                rows="3"
              />
            ) : (
              <span>{record.allergies || 'Không có'}</span>
            )}
          </div>
        </div>

        <div className="pr-actions">
          {isEditing ? (
            <div style={{ display: 'flex', gap: '12px' }}>
              <button className="btn-cancel" onClick={() => setIsEditing(false)} disabled={loading}>
                Hủy
              </button>
              <button className="btn-confirm-save" onClick={handleSave} disabled={loading}>
                {loading ? 'Đang lưu...' : 'Lưu thay đổi'}
              </button>
            </div>
          ) : (
            <button className="btn-edit-info" onClick={() => setIsEditing(true)}>
              Thay đổi thông tin
            </button>
          )}
        </div>
      </div>
    </>
  );
}