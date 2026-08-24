import { useState, useEffect } from 'react';
import { useSearchParams } from 'react-router-dom';
import { apiClient } from '../../services/api';

import '../../css/prescriptions/print-prescription.css';

export default function PrintPrescription() {
  const [searchParams] = useSearchParams();
  const formIdParam = searchParams.get('formId') || '';
  const [examData, setExamData] = useState(null);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    const fetchAndPrint = async () => {
      if (!formIdParam) return;
      try {
        const res = await apiClient.get(`/api/v1/examination/${formIdParam}`);
        const data = res.data?.dataReponse || res.data?.DataReponse || {};
        setExamData(data);

        setTimeout(() => {
          window.print();
        }, 500);
      } catch (error) {
        console.error('Lỗi tải dữ liệu in:', error);
      } finally {
        setLoading(false);
      }
    };
    fetchAndPrint();
  }, [formIdParam]);

  if (loading) return <div style={{ padding: '20px', textAlign: 'center' }}>Đang chuẩn bị trang in...</div>;
  if (!examData) return <div style={{ padding: '20px', textAlign: 'center' }}>Không tìm thấy thông tin đơn thuốc!</div>;

  const meds = examData.medicines || examData.Medicines || [];

  return (
    <div className="print-container">
      <button
        className="no-print"
        onClick={() => window.print()}
        style={{
          marginBottom: '15px',
          padding: '8px 16px',
          cursor: 'pointer',
          border: '1px solid #ccc',
          borderRadius: '4px',
        }}
      >
        🖨️ Bấm vào đây để In
      </button>

      <div className="print-header">
        <p className="clinic-name">Phòng Khám ABC</p>
        <p className="clinic-info">Địa chỉ: ABC, Quận ABC, TP.HCM</p>
        <p className="clinic-info">Điện thoại: 1111.111.111</p>
      </div>

      <div className="print-title">ĐƠN THUỐC</div>

      <div className="patient-info">
        <div>
          <strong>Họ và tên bệnh nhân:</strong>{' '}
          {examData.patientName || examData.fullName || '...........................................'}
        </div>
        <div>
          <strong>Chẩn đoán:</strong>{' '}
          {examData.diagnosis || examData.Diagnosis || '...........................................'}
        </div>
        <div>
          <strong>Mã phiếu:</strong> {formIdParam}
        </div>
      </div>

      <div className="med-list">
        <strong>Chỉ định dùng thuốc:</strong>
        {meds.length === 0 ? (
          <p style={{ fontStyle: 'italic', marginLeft: '15px' }}>Không có thuốc được kê.</p>
        ) : (
          meds.map((m, idx) => (
            <div key={idx} className="med-item">
              <div className="med-name">
                {idx + 1}. {m.medicineName || m.MedicineName}
                <span style={{ float: 'right' }}>Số lượng: {m.prescribedQuantity || m.PrescribedQuantity}</span>
              </div>
              <div className="med-usage">- Liều dùng: {m.dosage || m.Dosage || 'Theo chỉ định'}</div>
              <div className="med-usage">- Cách dùng: {m.usage || m.Usage || ''}</div>
            </div>
          ))
        )}
      </div>

      <div className="print-footer-section">
        <div style={{ width: '50%', fontStyle: 'italic' }}>
          <p>
            <strong>Lời dặn:</strong> Khám lại mang theo đơn này.
          </p>
        </div>
        <div className="signature-box">
          <p style={{ margin: '0 0 60px 0' }}>
            <em>
              Ngày {new Date().getDate()} tháng {new Date().getMonth() + 1} năm {new Date().getFullYear()}
            </em>
            <br />
            <strong>Bác sĩ điều trị</strong>
          </p>
          <p>
            <strong>{examData.doctorName || 'Bác sĩ chuyên khoa'}</strong>
          </p>
        </div>
      </div>
    </div>
  );
}
