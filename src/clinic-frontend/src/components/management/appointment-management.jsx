import { useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import { apiClient } from '../../services/api';
import Alert from '../common/alert';
import { formatDateVN } from '../../utils/date-formatter';
import '../../css/management/appointment-management.css';

const Role = {
  ADMIN_VT01: 'VT-01',
  DOCTOR_VT02: 'VT-02',
  RECEPTIONIST_VT03: 'VT-03',
};

const AppointmentStatus = {
  PENDING: 'S-01',
  CONFIRMED: 'S-02',
  EXAMINED: 'S-03',
  COMPLETED: 'S-04',
  CANCELLED: 'S-05',
  MISSED: 'S-06',
};

const getStatusBadgeClass = (status) => {
  switch (status) {
    case 'Chờ xác nhận':
      return 'badge-pending';
    case 'Đã xác nhận':
      return 'badge-confirmed';
    case 'Đã khám':
      return 'badge-examined';
    case 'Hoàn thành':
      return 'badge-completed';
    case 'Đã hủy':
    case 'Bỏ hẹn':
      return 'badge-cancelled';
    default:
      return 'badge-default';
  }
};

export default function AppointmentManager() {
  const navigate = useNavigate();
  const [appointments, setAppointments] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);

  const [loadingAppointmentId, setLoadingAppointmentId] = useState(null);
  const [alertInfo, setAlertInfo] = useState({ type: 'success', message: '' });

  const getUserRole = () => {
    const role = localStorage.getItem('roleId');
    if (role) return role;
    try {
      const userObj = JSON.parse(localStorage.getItem('user'));
      return userObj?.roleId;
    } catch {
      return null;
    }
  };

  const userRole = getUserRole();
  const isStaff = userRole === Role.ADMIN_VT01 || userRole === Role.RECEPTIONIST_VT03;
  const canConfirm =
    userRole === Role.ADMIN_VT01 || userRole === Role.RECEPTIONIST_VT03 || userRole === Role.DOCTOR_VT02;
  const canCancelOrUpdate = userRole === Role.ADMIN_VT01 || userRole === Role.RECEPTIONIST_VT03;

  const [activeTab, setActiveTab] = useState(isStaff ? 'ALL' : 'CONFIRMED');

  useEffect(() => {
    const controller = new AbortController();

    const loadData = async () => {
      try {
        setError(null);
        const response = await apiClient.get('/api/v1/appointments/all', {
          signal: controller.signal,
        });
        setAppointments(response.data?.dataReponse || []);
      } catch (err) {
        if (err.name === 'CanceledError') return;
        if (err.response?.status === 403) {
          setError('Bạn không có quyền xem danh sách lịch khám này.');
        } else {
          setError(err.response?.data?.message || 'Không thể tải danh sách lịch hẹn. Vui lòng thử lại sau.');
        }
      } finally {
        setLoading(false);
      }
    };

    loadData();

    return () => controller.abort();
  }, []);

  const handleConfirm = async (appointmentId, currentStatus) => {
    try {
      setLoadingAppointmentId(appointmentId);

      let newStatusId = AppointmentStatus.CONFIRMED;
      let newStatusName = 'Đã xác nhận';

      if (currentStatus === 'Đã xác nhận') {
        newStatusId = AppointmentStatus.EXAMINED;
        newStatusName = 'Đã khám';
      } else if (currentStatus === 'Đã khám') {
        newStatusId = AppointmentStatus.COMPLETED;
        newStatusName = 'Hoàn thành';
      }

      await apiClient.patch('/api/v1/appointments', { appointmentId, newStatusId });
      setAlertInfo({ type: 'success', message: 'Cập nhật trạng thái thành công!' });

      setAppointments((prev) =>
        prev.map((appt) => (appt.appointmentId === appointmentId ? { ...appt, statusName: newStatusName } : appt))
      );
    } catch (err) {
      setAlertInfo({ type: 'error', message: err.response?.data?.message || 'Không thể cập nhật trạng thái.' });
    } finally {
      setLoadingAppointmentId(null);
    }
  };

  const handleCancel = async (appointmentId) => {
    if (!window.confirm('Bạn có chắc chắn muốn hủy lịch hẹn này?')) return;
    try {
      setLoadingAppointmentId(appointmentId);
      await apiClient.put('/api/v1/appointments/cancel', { appointmentId });
      setAlertInfo({ type: 'success', message: 'Hủy lịch thành công!' });
      setAppointments((prev) =>
        prev.map((appt) => (appt.appointmentId === appointmentId ? { ...appt, statusName: 'Đã hủy' } : appt))
      );
    } catch (err) {
      setAlertInfo({ type: 'error', message: err.response?.data?.message || 'Không thể hủy lịch.' });
    } finally {
      setLoadingAppointmentId(null);
    }
  };

  const handleUpdate = (appointmentId) => {
    alert(`Mở form cập nhật cho lịch khám: ${appointmentId}`);
  };

  // 🌟 Hàm điều hướng sang trang lập phiếu khám kèm appointmentId
  const handleCreateExaminationForm = (appointmentId) => {
    navigate(`/create-examination?appointmentId=${appointmentId}`);
  };

  const validAppointments = isStaff
    ? appointments
    : appointments.filter(
        (appt) => appt.statusName === 'Đã xác nhận' || appt.statusName === 'Đã khám' || appt.statusName === 'Hoàn thành'
      );

  const filteredAppointments = validAppointments.filter((appt) => {
    if (activeTab === 'ALL') return true;
    if (activeTab === 'PENDING') return appt.statusName === 'Chờ xác nhận';
    if (activeTab === 'CONFIRMED') return appt.statusName === 'Đã xác nhận';
    if (activeTab === 'EXAMINED') return appt.statusName === 'Đã khám';
    if (activeTab === 'COMPLETED') return appt.statusName === 'Hoàn thành';
    if (activeTab === 'CANCELLED_MISSED') return appt.statusName === 'Đã hủy' || appt.statusName === 'Bỏ hẹn';
    return true;
  });

  if (loading) {
    return (
      <div className="loading-state">
        <div className="spinner"></div>
        <br />
        Đang tải danh sách...
      </div>
    );
  }

  if (error) {
    return <div className="error-state">{error}</div>;
  }

  return (
    <div className="am-container">
      <Alert
        type={alertInfo.type}
        message={alertInfo.message}
        onClose={() => setAlertInfo((prev) => ({ ...prev, message: '' }))}
      />

      <h2 className="am-header">Quản lý lịch khám</h2>

      <div className="am-tabs">
        <button onClick={() => setActiveTab('ALL')} className={`am-tab-btn ${activeTab === 'ALL' ? 'active' : ''}`}>
          Tất cả ({validAppointments.length})
        </button>

        {isStaff && (
          <button
            onClick={() => setActiveTab('PENDING')}
            className={`am-tab-btn ${activeTab === 'PENDING' ? 'active' : ''}`}
          >
            Chờ xác nhận ({validAppointments.filter((a) => a.statusName === 'Chờ xác nhận').length})
          </button>
        )}

        <button
          onClick={() => setActiveTab('CONFIRMED')}
          className={`am-tab-btn ${activeTab === 'CONFIRMED' ? 'active' : ''}`}
        >
          Đã xác nhận ({validAppointments.filter((a) => a.statusName === 'Đã xác nhận').length})
        </button>

        <button
          onClick={() => setActiveTab('EXAMINED')}
          className={`am-tab-btn ${activeTab === 'EXAMINED' ? 'active' : ''}`}
        >
          Đã khám ({validAppointments.filter((a) => a.statusName === 'Đã khám').length})
        </button>

        <button
          onClick={() => setActiveTab('COMPLETED')}
          className={`am-tab-btn ${activeTab === 'COMPLETED' ? 'active' : ''}`}
        >
          Hoàn thành ({validAppointments.filter((a) => a.statusName === 'Hoàn thành').length})
        </button>

        {isStaff && (
          <button
            onClick={() => setActiveTab('CANCELLED_MISSED')}
            className={`am-tab-btn ${activeTab === 'CANCELLED_MISSED' ? 'active' : ''}`}
          >
            Đã hủy ({validAppointments.filter((a) => a.statusName === 'Đã hủy' || a.statusName === 'Bỏ hẹn').length})
          </button>
        )}
      </div>

      {filteredAppointments.length === 0 ? (
        <div className="empty-state">
          <span className="empty-icon">📭</span>
          Không có lịch hẹn nào trong trạng thái này.
        </div>
      ) : (
        <div className="am-table-wrapper">
          <table className="am-table">
            <thead>
              <tr>
                <th>Mã lịch</th>
                <th>Bệnh nhân</th>
                <th>Email</th>
                <th>Số điện thoại</th>
                <th>Bác sĩ</th>
                <th>Thời gian</th>
                <th className="text-center">Trạng thái</th>
                <th className="text-center">Cập nhật | Hành động</th>
              </tr>
            </thead>
            <tbody>
              {filteredAppointments.map((appt) => {
                const isFinishedOrCancelled =
                  appt.statusName === 'Đã hủy' || appt.statusName === 'Bỏ hẹn' || appt.statusName === 'Hoàn thành';
                const isRowLoading = loadingAppointmentId === appt.appointmentId;
                const canClickConfirmBtn =
                  (appt.statusName === 'Chờ xác nhận' && isStaff) ||
                  (appt.statusName === 'Đã xác nhận' && canConfirm) ||
                  (appt.statusName === 'Đã khám' && canConfirm);

                let btnText = 'Xác nhận';
                let btnClass = 'btn-confirm';

                if (appt.statusName === 'Đã xác nhận') {
                  btnText = 'Đã khám';
                  btnClass = 'btn-examined';
                }
                if (appt.statusName === 'Đã khám') {
                  btnText = 'Hoàn thành';
                  btnClass = 'btn-complete';
                }

                const badgeClass = getStatusBadgeClass(appt.statusName);
                const showConfirmBtn = canConfirm && appt.statusName !== 'Hoàn thành';
                const showUpdateCancelBtn = canCancelOrUpdate && !isFinishedOrCancelled;
                
                const showExamFormBtn = userRole === Role.DOCTOR_VT02 && appt.statusName === 'Đã khám';
                const hasAnyAction = showConfirmBtn || showUpdateCancelBtn || showExamFormBtn;

                return (
                  <tr key={appt.appointmentId}>
                    <td>{appt.appointmentId}</td>
                    <td>{appt.FullName || appt.fullName}</td>
                    <td className="text-gray">{appt.Email || appt.email}</td>
                    <td>{appt.PhoneNumber || appt.phoneNumber}</td>
                    <td>{appt.doctorName}</td>
                    <td>
                      <div>{formatDateVN(appt.appointmentDate)}</div>
                      <div className="text-time">
                        {appt.startTime?.substring(0, 5)} - {appt.endTime?.substring(0, 5)}
                      </div>
                    </td>
                    <td className="text-center">
                      <span className={`status-badge ${badgeClass}`}>{appt.statusName}</span>
                    </td>

                    <td className="action-cell">
                      {!hasAnyAction ? (
                        <span className="action-empty">-</span>
                      ) : (
                        <div
                          className="action-btn-group"
                          style={{
                            display: 'flex',
                            gap: '6px',
                            alignItems: 'center',
                            justifyContent: 'center',
                            flexWrap: 'wrap',
                          }}
                        >
                          {showExamFormBtn && (
                            <button
                              onClick={() => handleCreateExaminationForm(appt.appointmentId)}
                              className="btn-action"
                              style={{
                                backgroundColor: '#0284c7',
                                color: '#ffffff',
                                border: 'none',
                                padding: '6px 12px',
                                borderRadius: '4px',
                                fontSize: '13px',
                                fontWeight: 600,
                                cursor: 'pointer',
                              }}
                            >
                              Lập phiếu khám
                            </button>
                          )}

                          {showConfirmBtn && (
                            <button
                              onClick={() => handleConfirm(appt.appointmentId, appt.statusName)}
                              disabled={isRowLoading || !canClickConfirmBtn}
                              className={`btn-action ${btnClass}`}
                            >
                              {isRowLoading ? '...' : btnText}
                            </button>
                          )}

                          {showUpdateCancelBtn && (
                            <>
                              <button
                                onClick={() => handleUpdate(appt.appointmentId)}
                                disabled={isRowLoading}
                                className="btn-action btn-update"
                              >
                                Sửa
                              </button>
                              <button
                                onClick={() => handleCancel(appt.appointmentId)}
                                disabled={isRowLoading}
                                className="btn-action btn-cancel"
                              >
                                Hủy
                              </button>
                            </>
                          )}
                        </div>
                      )}
                    </td>
                  </tr>
                );
              })}
            </tbody>
          </table>
        </div>
      )}
    </div>
  );
}
