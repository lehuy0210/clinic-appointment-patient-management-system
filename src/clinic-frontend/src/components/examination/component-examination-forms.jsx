import { useState, useEffect, useCallback } from 'react';
import { apiClient } from '../../services/api';
import Alert from '../common/alert';
import { formatDateVN } from '../../utils/date-formatter';
import ExaminationFormDetailModal from './examination-form-detail-modal.jsx';
import '../../css/examination/examination-forms.css';

export default function ExaminationFormsList() {
  const [forms, setForms] = useState([]);
  const [loading, setLoading] = useState(true);
  const [alert, setAlert] = useState({ type: '', message: '' });

  const [selectedFormId, setSelectedFormId] = useState(null);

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
                <th>Ngày khám</th>
                <th>Trạng thái</th>
                <th style={{ textAlign: 'center' }}>Thao tác</th>
              </tr>
            </thead>
            <tbody>
              {forms.map((form, index) => {
                const formId = form.formId || form.FormId || 'N/A';
                const patientName = form.fullName || form.FullName || 'N/A';
                const doctorName = form.doctorName || form.DoctorName || 'N/A';

                const rawDate = form.examinationDate || form.ExaminationDate;
                const formattedDate = rawDate ? formatDateVN(rawDate) : 'N/A';

                const statusText = form.status || form.Status || 'Hoàn thành';

                return (
                  <tr key={formId !== 'N/A' ? formId : index}>
                    <td>{formId}</td>
                    <td>{patientName}</td>
                    <td>{doctorName}</td>
                    <td>{formattedDate}</td>
                    <td>
                      <span className={`ef-status ${statusText.toLowerCase().replace(/\s+/g, '-')}`}>{statusText}</span>
                    </td>
                    <td style={{ textAlign: 'center' }}>
                      <button
                        onClick={() => setSelectedFormId(formId)}
                        style={{
                          padding: '6px 14px',
                          backgroundColor: '#0284c7',
                          color: '#fff',
                          border: 'none',
                          borderRadius: '6px',
                          cursor: 'pointer',
                          fontSize: '13px',
                          fontWeight: '500',
                          transition: 'background 0.2s',
                        }}
                      >
                        Xem chi tiết
                      </button>
                    </td>
                  </tr>
                );
              })}
            </tbody>
          </table>
        ) : (
          <div className="ef-no-data">Không có phiếu khám nào được tìm thấy.</div>
        )}
      </div>

      <ExaminationFormDetailModal formId={selectedFormId} onClose={() => setSelectedFormId(null)} />
    </div>
  );
}
