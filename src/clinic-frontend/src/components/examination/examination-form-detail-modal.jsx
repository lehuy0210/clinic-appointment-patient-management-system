import { useState, useEffect } from 'react';
import { apiClient } from '../../services/api';
import '../../css/examination/examination-form-detail-modal.css';

export default function ExaminationFormDetailModal({ formId, onClose }) {
  const [detail, setDetail] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  useEffect(() => {
    const fetchDetail = async () => {
      try {
        setLoading(true);
        const response = await apiClient.get(`/api/v1/examination/${formId}`);
        const data = response.data?.dataReponse || response.data?.data || response.data;
        setDetail(data);
      } catch (err) {
        setError(err.response?.data?.message || 'Không thể tải chi tiết phiếu khám.');
      } finally {
        setLoading(false);
      }
    };

    if (formId) {
      fetchDetail();
    }
  }, [formId]);

  if (!formId) return null;

  return (
    <div className="ef-modal-overlay">
      <div className="ef-modal-content">
        {loading ? (
          <div className="ef-modal-loading">Đang tải chi tiết phiếu khám...</div>
        ) : error ? (
          <div>
            <p style={{ color: '#ef4444' }}>{error}</p>
            <div className="ef-modal-footer">
              <button className="ef-modal-btn-close" onClick={onClose}>
                Đóng
              </button>
            </div>
          </div>
        ) : detail ? (
          <>
            <h3 className="ef-modal-header">Chi tiết phiếu khám #{detail.formId || detail.FormId}</h3>

            <div className="ef-modal-info-grid">
              <div>
                <strong>Bệnh nhân:</strong> {detail.fullName || detail.FullName}
              </div>
              <div>
                <strong>Bác sĩ phụ trách:</strong> {detail.doctorName || detail.DoctorName}
              </div>
            </div>

            <div className="ef-modal-section">
              <strong className="ef-modal-label">Chẩn đoán:</strong>
              <div className="ef-modal-box">{detail.diagnosis || detail.Diagnosis || 'Không có chẩn đoán'}</div>
            </div>

            <div className="ef-modal-grid-2" style={{ marginBottom: '16px' }}>
              <div>
                <strong className="ef-modal-label">Yêu cầu xét nghiệm:</strong>
                <div className="ef-modal-box">{detail.labTestRequest || detail.LabTestRequest || 'Không có'}</div>
              </div>
              <div>
                <strong className="ef-modal-label">Kết quả xét nghiệm:</strong>
                <div className="ef-modal-box">{detail.labTestResult || detail.LabTestResult || 'Chưa có kết quả'}</div>
              </div>
            </div>

            <div className="ef-modal-section">
              <strong className="ef-modal-label" style={{ marginBottom: '8px' }}>
                Danh sách thuốc kê đơn:
              </strong>
              {(detail.medicines || detail.Medicines)?.length > 0 ? (
                <table className="ef-modal-table">
                  <thead>
                    <tr>
                      <th>Tên thuốc</th>
                      <th>Liều dùng</th>
                      <th style={{ textAlign: 'center' }}>Số lượng</th>
                    </tr>
                  </thead>
                  <tbody>
                    {(detail.medicines || detail.Medicines).map((med, idx) => (
                      <tr key={idx}>
                        <td>{med.medicineName || med.MedicineName}</td>
                        <td>{med.dosage || med.Dosage}</td>
                        <td style={{ textAlign: 'center' }}>{med.prescribedQuantity ?? med.PrescribedQuantity}</td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              ) : (
                <p style={{ color: '#94a3b8', fontStyle: 'italic', fontSize: '13px', margin: 0 }}>
                  Không có thuốc nào được kê trong đơn này.
                </p>
              )}
            </div>

            <div className="ef-modal-footer">
              <button className="ef-modal-btn-close" onClick={onClose}>
                Đóng
              </button>
            </div>
          </>
        ) : null}
      </div>
    </div>
  );
}
