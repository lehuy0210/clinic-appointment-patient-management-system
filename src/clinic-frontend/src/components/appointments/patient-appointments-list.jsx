import { useState, useEffect, useCallback } from 'react';
import { apiClient } from '../../services/api';
import Alert from '../common/alert';
import { formatDateVN } from '../../utils/date-formatter';
import '../../css/appointments/patient-appointments.css';

export default function PatientAppointmentsList() {
  const [appointments, setAppointments] = useState([]);
  const [loading, setLoading] = useState(true);
  const [alert, setAlert] = useState({ type: '', message: '' });

  const fetchAppointments = useCallback(async () => {
    try {
      setLoading(true);
      const response = await apiClient.get('/api/v1/appointments');
      const dataResponse = response.data?.dataReponse || response.data?.data || response.data;

      setAppointments(Array.isArray(dataResponse) ? dataResponse : []);
    } catch (error) {
      const errorMsg = error.response?.data?.error?.message || error.response?.data?.message || '';
      if (errorMsg.toLowerCase().includes('rỗng') || errorMsg.toLowerCase().includes('không tìm thấy')) {
        setAppointments([]);
      } else {
        setAlert({
          type: 'error',
          message: errorMsg || 'Không thể tải danh sách lịch khám.',
        });
      }
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    // eslint-disable-next-line react-hooks/set-state-in-effect
    fetchAppointments();
  }, [fetchAppointments]);

  const getStatusClass = (item) => {
    const id = item.statusId || item.StatusId;
    const name = (item.statusName || item.StatusName || item.status || '').toLowerCase();

    if (id) {
      switch (id) {
        case 'S-01': return 'pa-status-pending';
        case 'S-02': return 'pa-status-confirmed';
        case 'S-03':
        case 'S-04': return 'pa-status-completed';
        case 'S-05':
        case 'S-06': return 'pa-status-cancelled';
        case 'S-07': return 'pa-status-waitlist';
        default: return 'pa-status-pending';
      }
    }

    if (name.includes('chờ xác nhận')) return 'pa-status-pending';
    if (name.includes('đã xác nhận')) return 'pa-status-confirmed';
    if (name.includes('đã khám') || name.includes('hoàn tất')) return 'pa-status-completed';
    if (name.includes('đã hủy') || name.includes('vắng mặt')) return 'pa-status-cancelled';
    if (name.includes('hàng chờ') || name.includes('chờ xếp lịch')) return 'pa-status-waitlist';

    return 'pa-status-pending';
  };

  if (loading) {
    return <div className="pa-loading">Đang tải danh sách lịch khám...</div>;
  }

  return (
    <div className="pa-container">
      <h2 className="pa-page-title">Danh sách lịch khám</h2>

      {alert.message && (
        <Alert type={alert.type} message={alert.message} onClose={() => setAlert({ type: '', message: '' })} />
      )}

      <div className="pa-table-wrapper">
        {appointments.length > 0 ? (
          <table className="pa-table">
            <thead>
              <tr>
                <th>Mã lịch khám</th>
                <th>Bác sĩ</th>
                <th>Ngày khám</th>
                <th>Khung giờ</th>
                <th>Trạng thái</th>
              </tr>
            </thead>
            <tbody>
              {appointments.map((item, index) => {
                const rawDate = item.appointmentDate || item.date;
                const formattedDate = rawDate ? formatDateVN(rawDate) : 'N/A';

                let timeSlotDisplay =
                  item.startTime || item.timeSlot?.startTime || item.timeSlot || item.time || item.slot || 'N/A';

                if (typeof timeSlotDisplay === 'string' && timeSlotDisplay !== 'N/A') {
                  if (timeSlotDisplay.includes('T')) {
                    timeSlotDisplay = timeSlotDisplay.split('T')[1];
                  }
                  timeSlotDisplay = timeSlotDisplay.substring(0, 5);
                }

                const statusText = item.statusName || item.StatusName || item.status || item.Status || 'Chờ xác nhận';

                const statusClassName = getStatusClass(item);

                return (
                  <tr key={item.appointmentId || item.id || index}>
                    <td>{item.appointmentId || item.id || 'N/A'}</td>
                    <td>{item.doctorName || 'N/A'}</td>
                    <td>{formattedDate}</td>
                    <td>{timeSlotDisplay}</td>
                    <td>
                      <span className={`pa-status ${statusClassName}`}>{statusText}</span>
                    </td>
                  </tr>
                );
              })}
            </tbody>
          </table>
        ) : (
          <div className="pa-no-data">Không có lịch khám nào được tìm thấy.</div>
        )}
      </div>
    </div>
  );
}