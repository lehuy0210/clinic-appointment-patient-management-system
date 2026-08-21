import { useState, useEffect, useCallback } from 'react';
import { apiClient } from '../../services/api';
import Alert from '../common/alert';
import '../../css/examination/examination-forms.css';

export default function ExaminationFormsList() {
  const [forms, setForms] = useState([]);
  const [loading, setLoading] = useState(true);
  const [alert, setAlert] = useState({ type: '', message: '' });

  const fetchForms = useCallback(async () => {
    try {
      setLoading(true);
      const response = await apiClient.get('/api/v1/examination');
      const dataResponse = response.data?.dataReponse || response.data?.data || response.data;

      setForms(Array.isArray(dataResponse) ? dataResponse : []);
    } catch (error) {
      const errorMsg = error.response?.data?.error?.message || error.response?.data?.message || '';

      if (errorMsg.toLowerCase().includes('rỗng') || errorMsg.toLowerCase().includes('không tìm thấy')) {
        setForms([]);
      } else {
        setAlert({
          type: 'error',
          message: errorMsg || 'Không thể tải danh sách phiếu khám.',
        });
      }
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    // eslint-disable-next-line react-hooks/set-state-in-effect
    fetchForms();
  }, [fetchForms]);

  if (loading) {
    return <div className="ef-loading">Đang tải danh sách phiếu khám...</div>;
  }

  return (
    <div className="ef-container">
      <h2 className="ef-page-title">Danh sách phiếu khám bệnh</h2>

      {alert.message && (
        <Alert type={alert.type} message={alert.message} onClose={() => setAlert({ type: '', message: '' })} />
      )}

      <div className="ef-table-wrapper">
        {forms.length > 0 ? (
          <table className="ef-table">
            <thead>
              <tr>
                <th>Mã phiếu</th>
                <th>Bệnh nhân</th>
                <th>Bác sĩ</th>
                <th>Chuyên khoa</th>
                <th>Ngày khám</th>
                <th>Trạng thái</th>
              </tr>
            </thead>
            <tbody>
              {forms.map((form, index) => (
                <tr key={form.id || index}>
                  <td>#{form.id || form.appointmentId || 'N/A'}</td>
                  <td>{form.patientName || 'N/A'}</td>
                  <td>{form.doctorName || 'N/A'}</td>
                  <td>{form.specialtyName || 'N/A'}</td>
                  <td>{form.examinationDate || form.appointmentDate || 'N/A'}</td>
                  <td>
                    <span className={`ef-status ${form.status?.toLowerCase() || 'active'}`}>
                      {form.status || 'Hoàn thành'}
                    </span>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        ) : (
          <div className="ef-no-data">Không có phiếu khám nào được tìm thấy.</div>
        )}
      </div>
    </div>
  );
}
