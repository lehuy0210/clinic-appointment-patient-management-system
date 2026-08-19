import '../../css/patients/get-patient-record-detail.css';
import { formatDateVN } from '../../utils/date-formatter';

export default function PatientRecordDetail({ record }) {
  if (!record) {
    return <div className="empty-state">Chưa có thông tin hồ sơ bệnh án.</div>;
  }

  return (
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
        {/* Dòng 1 */}
        <div className="pr-field">
          <label>Họ và tên</label>
          <span>{record.fullName || '—'}</span>
        </div>
        <div className="pr-field">
          <label>Giới tính</label>
          <span>{record.gender || '—'}</span>
        </div>
        <div className="pr-field">
          <label>Ngày sinh</label>
          <span>{record.dateOfBirth ? formatDateVN(record.dateOfBirth) : '—'}</span>
        </div>

        <div className="pr-field">
          <label>Điện thoại</label>
          <span>{record.phoneNumber || '—'}</span>
        </div>
        <div className="pr-field address-field">
          <label>Địa chỉ</label>
          <span>{record.address || '—'}</span>
        </div>

        <div className="pr-field full-field">
          <label>Tiền sử bệnh</label>
          <span>{record.medicalHistory || 'Không có'}</span>
        </div>

        <div className="pr-field full-field">
          <label>Dị ứng</label>
          <span>{record.allergies || 'Không có'}</span>
        </div>
      </div>

      <div className="pr-actions">
        <button className="btn-edit-info">Thay đổi thông tin</button>
      </div>
    </div>
  );
}
