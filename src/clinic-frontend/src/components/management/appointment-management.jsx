import { useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import { apiClient } from '../../services/api';
import Alert from '../common/alert';
import { formatDateVN } from '../../utils/date-formatter';
import '../../css/management/appointment-management.css';

const Role = {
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

  const [currentPage, setCurrentPage] = useState(1);
  const itemsPerPage = 5;

  const [searchPhone, setSearchPhone] = useState('');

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
  const isReceptionist = userRole === Role.RECEPTIONIST_VT03;
  const isDoctor = userRole === Role.DOCTOR_VT02;

  const [activeTab, setActiveTab] = useState(isReceptionist ? 'ALL' : 'CONFIRMED');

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
      const errorMsg =
        err.response?.data?.error?.message ||
        err.response?.data?.message ||
        'Không thể cập nhật trạng thái.';

      setAlertInfo({ type: 'error', message: errorMsg });
    } finally {
      setLoadingAppointmentId(null);
    }
  };

  const handleCancel = (appointmentId) => {
    setAlertInfo({
      type: 'confirm',
      message: 'Bạn có chắc chắn muốn hủy lịch hẹn này?',
      onConfirm: async () => {
        setAlertInfo({ type: 'success', message: '' }); // Tắt hộp thoại xác nhận
        try {
          setLoadingAppointmentId(appointmentId);
          await apiClient.put('/api/v1/appointments/cancel', { appointmentId });

          setAlertInfo({ type: 'success', message: 'Hủy lịch thành công!' });

          setAppointments((prev) =>
            prev.map((appt) => (appt.appointmentId === appointmentId ? { ...appt, statusName: 'Đã hủy' } : appt))
          );
        } catch (err) {
          const errorMsg =
            err.response?.data?.error?.message ||
            err.response?.data?.message ||
            'Không thể hủy lịch.';

          setAlertInfo({ type: 'error', message: errorMsg });
        } finally {
          setLoadingAppointmentId(null);
        }
      }
    });
  };

  const handleUpdate = (appt) => {
    const patientId = appt.PatientId || appt.patientId;

    navigate(`/booking-appointment?mode=update&oldApptId=${appt.appointmentId}&patientId=${patientId}`);
  };

  const handleCreateExaminationForm = (appointmentId) => {
    navigate(`/create-examination?appointmentId=${appointmentId}`);
  };

  const validAppointments = isReceptionist
    ? appointments
    : appointments.filter(
      (appt) => appt.statusName === 'Đã xác nhận' || appt.statusName === 'Đã khám' || appt.statusName === 'Hoàn thành'
    );

  const filteredAppointments = validAppointments.filter((appt) => {
    let matchTab = false;
    if (activeTab === 'ALL') matchTab = true;
    else if (activeTab === 'PENDING') matchTab = appt.statusName === 'Chờ xác nhận';
    else if (activeTab === 'CONFIRMED') matchTab = appt.statusName === 'Đã xác nhận';
    else if (activeTab === 'EXAMINED') matchTab = appt.statusName === 'Đã khám';
    else if (activeTab === 'COMPLETED') matchTab = appt.statusName === 'Hoàn thành';
    else if (activeTab === 'CANCELLED_MISSED') matchTab = appt.statusName === 'Đã hủy' || appt.statusName === 'Bỏ hẹn';

    const phone = appt.PhoneNumber || appt.phoneNumber || '';
    const matchPhone = phone.includes(searchPhone.trim());

    return matchTab && matchPhone;
  });

  const totalPages = Math.ceil(filteredAppointments.length / itemsPerPage) || 1;
  const indexOfLastItem = currentPage * itemsPerPage;
  const indexOfFirstItem = indexOfLastItem - itemsPerPage;
  const currentAppointments = filteredAppointments.slice(indexOfFirstItem, indexOfLastItem);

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
        onConfirm={alertInfo.onConfirm}
      />

      <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: '24px' }}>
        <h2 className="am-header" style={{ marginBottom: 0 }}>
          Quản lý lịch khám
        </h2>
        <input
          type="text"
          placeholder="🔍 Tìm số điện thoại..."
          value={searchPhone}
          onChange={(e) => {
            setSearchPhone(e.target.value);
            setCurrentPage(1);
          }}
          style={{
            width: '260px',
            padding: '10px 16px',
            borderRadius: '20px',
            border: '1px solid #cbd5e1',
            fontSize: '14px',
            outline: 'none',
            transition: 'all 0.2s',
          }}
          onFocus={(e) => {
            e.target.style.borderColor = '#0284c7';
            e.target.style.boxShadow = '0 0 0 3px rgba(2, 132, 199, 0.1)';
          }}
          onBlur={(e) => {
            e.target.style.borderColor = '#cbd5e1';
            e.target.style.boxShadow = 'none';
          }}
        />
      </div>

      <div className="am-tabs">
        <button
          onClick={() => {
            setActiveTab('ALL');
            setCurrentPage(1);
          }}
          className={`am-tab-btn ${activeTab === 'ALL' ? 'active' : ''}`}
        >
          Tất cả (
          {validAppointments.filter((a) => (a.PhoneNumber || a.phoneNumber || '').includes(searchPhone.trim())).length})
        </button>

        {isReceptionist && (
          <button
            onClick={() => {
              setActiveTab('PENDING');
              setCurrentPage(1);
            }}
            className={`am-tab-btn ${activeTab === 'PENDING' ? 'active' : ''}`}
          >
            Chờ xác nhận (
            {
              validAppointments.filter(
                (a) =>
                  a.statusName === 'Chờ xác nhận' && (a.PhoneNumber || a.phoneNumber || '').includes(searchPhone.trim())
              ).length
            }
            )
          </button>
        )}

        <button
          onClick={() => {
            setActiveTab('CONFIRMED');
            setCurrentPage(1);
          }}
          className={`am-tab-btn ${activeTab === 'CONFIRMED' ? 'active' : ''}`}
        >
          Đã xác nhận (
          {
            validAppointments.filter(
              (a) =>
                a.statusName === 'Đã xác nhận' && (a.PhoneNumber || a.phoneNumber || '').includes(searchPhone.trim())
            ).length
          }
          )
        </button>

        {isDoctor && (
          <>
            <button
              onClick={() => {
                setActiveTab('EXAMINED');
                setCurrentPage(1);
              }}
              className={`am-tab-btn ${activeTab === 'EXAMINED' ? 'active' : ''}`}
            >
              Đã khám (
              {
                validAppointments.filter(
                  (a) =>
                    a.statusName === 'Đã khám' && (a.PhoneNumber || a.phoneNumber || '').includes(searchPhone.trim())
                ).length
              }
              )
            </button>

            <button
              onClick={() => {
                setActiveTab('COMPLETED');
                setCurrentPage(1);
              }}
              className={`am-tab-btn ${activeTab === 'COMPLETED' ? 'active' : ''}`}
            >
              Hoàn thành (
              {
                validAppointments.filter(
                  (a) =>
                    a.statusName === 'Hoàn thành' && (a.PhoneNumber || a.phoneNumber || '').includes(searchPhone.trim())
                ).length
              }
              )
            </button>
          </>
        )}

        {isReceptionist && (
          <button
            onClick={() => {
              setActiveTab('CANCELLED_MISSED');
              setCurrentPage(1);
            }}
            className={`am-tab-btn ${activeTab === 'CANCELLED_MISSED' ? 'active' : ''}`}
          >
            Đã hủy (
            {
              validAppointments.filter(
                (a) =>
                  (a.statusName === 'Đã hủy' || a.statusName === 'Bỏ hẹn') &&
                  (a.PhoneNumber || a.phoneNumber || '').includes(searchPhone.trim())
              ).length
            }
            )
          </button>
        )}
      </div>

      {filteredAppointments.length === 0 ? (
        <div className="empty-state">
          <span className="empty-icon">📭</span>
          {searchPhone
            ? 'Không tìm thấy lịch hẹn nào khớp với số điện thoại này.'
            : 'Không có lịch hẹn nào trong trạng thái này.'}
        </div>
      ) : (
        <>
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
                {currentAppointments.map((appt) => {
                  const isRowLoading = loadingAppointmentId === appt.appointmentId;

                  let btnText = '';
                  let btnClass = '';
                  let showConfirmBtn = false;

                  if (appt.statusName === 'Chờ xác nhận' && isReceptionist) {
                    showConfirmBtn = true;
                    btnText = 'Xác nhận';
                    btnClass = 'btn-confirm';
                  } else if (appt.statusName === 'Đã xác nhận' && isDoctor) {
                    showConfirmBtn = true;
                    btnText = 'Đã khám';
                    btnClass = 'btn-examined';
                  } else if (appt.statusName === 'Đã khám' && isDoctor) {
                    showConfirmBtn = true;
                    btnText = 'Hoàn thành';
                    btnClass = 'btn-complete';
                  }

                  const showUpdateCancelBtn =
                    isReceptionist && (appt.statusName === 'Chờ xác nhận' || appt.statusName === 'Đã xác nhận');

                  const showExamFormBtn = isDoctor && appt.statusName === 'Đã khám';

                  const hasAnyAction = showConfirmBtn || showUpdateCancelBtn || showExamFormBtn;
                  const badgeClass = getStatusBadgeClass(appt.statusName);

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
                          <div className="action-btn-group">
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
                                disabled={isRowLoading}
                                className={`btn-action ${btnClass}`}
                              >
                                {isRowLoading ? '...' : btnText}
                              </button>
                            )}

                            {showUpdateCancelBtn && (
                              <>
                                <button
                                  onClick={() => handleUpdate(appt)}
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

          {filteredAppointments.length > 0 && (
            <div className="am-pagination">
              <button
                className="am-btn-page"
                disabled={currentPage === 1}
                onClick={() => setCurrentPage((prev) => prev - 1)}
              >
                Trước
              </button>
              <span className="am-page-info">
                Trang {currentPage} / {totalPages}
              </span>
              <button
                className="am-btn-page"
                disabled={currentPage === totalPages}
                onClick={() => setCurrentPage((prev) => prev + 1)}
              >
                Sau
              </button>
            </div>
          )}
        </>
      )}
    </div>
  );
}
