import { useState, useEffect } from 'react';
import { useNavigate, useSearchParams } from 'react-router-dom';
import { apiClient } from '../../services/api';
import Alert from '../common/alert';
import '../../css/prescriptions/create-prescription.css';

export default function CreatePrescriptionComponent() {
  const [searchParams] = useSearchParams();
  const navigate = useNavigate();

  const formIdParam = searchParams.get('formId') || '';
  const appointmentIdParam = searchParams.get('appointmentId') || '';

  const [examInfo, setExamInfo] = useState(null);
  const [examHistory, setExamHistory] = useState([]);
  const [availableMedicines, setAvailableMedicines] = useState([]);
  const [loadingInfo, setLoadingInfo] = useState(true);

  const [isSubmitting, setIsSubmitting] = useState(false);

  const [medicines, setMedicines] = useState([
    { id: 1, medicineId: '', name: '', prescribedQuantity: '', dosage: '', usage: '' },
  ]);
  const [note, setNote] = useState('');
  const [alert, setAlert] = useState({ type: '', message: '' });

  const formatDisplayDate = (rawDate) => {
    if (!rawDate) return 'Chưa rõ ngày';
    if (rawDate.includes('/')) return rawDate;
    try {
      const dateObj = new Date(rawDate);
      if (!isNaN(dateObj.getTime())) {
        const day = String(dateObj.getDate()).padStart(2, '0');
        const month = String(dateObj.getMonth() + 1).padStart(2, '0');
        const year = dateObj.getFullYear();
        return `${day}/${month}/${year}`;
      }
    } catch {
      return rawDate;
    }
    return rawDate;
  };

  useEffect(() => {
    const fetchData = async () => {
      if (!formIdParam) {
        setLoadingInfo(false);
        return;
      }
      try {
        const examRes = await apiClient.get(`/api/v1/examination/${formIdParam}`);
        const examData = examRes.data || examRes;
        const currentExam = examData.dataReponse || examData.DataReponse || {};
        setExamInfo(currentExam);

        const medRes = await apiClient.get('/api/v1/medicines');
        const medData = medRes.data || medRes;
        let medList = medData.dataReponse || medData.DataReponse || medData.data || [];
        setAvailableMedicines(Array.isArray(medList) ? medList : []);

        const apptId = appointmentIdParam || currentExam?.appointmentId || currentExam?.AppointmentId;
        let finalHistory = [];

        if (apptId) {
          try {
            const historyRes = await apiClient.get(`/api/v1/examination/${apptId}/history`);
            const historyData = historyRes.data || historyRes;
            finalHistory = historyData.dataReponse || historyData.DataReponse || [];
          } catch {
            setAlert({
              type: 'warning',
              message: 'Không tải được lịch sử khám theo mã hẹn, hệ thống đang chuyển sang tải dự phòng...',
            });
          }
        }

        if (!finalHistory || finalHistory.length === 0) {
          const allRes = await apiClient.get('/api/v1/examination');
          const allData = allRes.data || allRes;
          const allForms = allData.dataReponse || allData.DataReponse || [];

          if (Array.isArray(allForms)) {
            finalHistory = allForms.filter(
              (form) =>
                form.patientId === currentExam.patientId ||
                form.PatientId === currentExam.PatientId ||
                form.fullName === currentExam.fullName ||
                form.patientName === currentExam.patientName
            );
          }
        }

        setExamHistory(Array.isArray(finalHistory) ? finalHistory : []);
      } catch (error) {
        const errorMsg =
          error.response?.data?.error?.message ||
          error.response?.data?.message ||
          'Đã xảy ra lỗi khi tải dữ liệu. Vui lòng kiểm tra lại kết nối mạng!';
        setAlert({ type: 'error', message: errorMsg });
      } finally {
        setLoadingInfo(false);
      }
    };

    fetchData();
  }, [formIdParam, appointmentIdParam]);

  const handleSelectMedicineFromList = (apiMed) => {
    if (isSubmitting) return;

    const medName = apiMed.name || apiMed.Name || apiMed.medicineName;
    const medId = apiMed.id || apiMed.Id || apiMed.medicineId;

    const isAlreadyAdded = medicines.some((m) => m.medicineId === medId || m.name === medName);
    if (isAlreadyAdded) {
      setAlert({ type: 'error', message: `Thuốc "${medName}" đã có trong đơn! Vui lòng chọn thuốc khác.` });
      return;
    }

    setAlert({ type: '', message: '' });

    const emptyRowIndex = medicines.findIndex((m) => !m.name);

    if (emptyRowIndex !== -1) {
      const updatedMedicines = [...medicines];
      updatedMedicines[emptyRowIndex].medicineId = medId;
      updatedMedicines[emptyRowIndex].name = medName;
      setMedicines(updatedMedicines);
    } else {
      const nextId = medicines.length > 0 ? Math.max(...medicines.map((m) => m.id)) + 1 : 1;
      setMedicines([
        ...medicines,
        { id: nextId, medicineId: medId, name: medName, prescribedQuantity: '', dosage: '', usage: '' },
      ]);
    }
  };

  const handleAddMedicine = () => {
    const nextId = medicines.length > 0 ? Math.max(...medicines.map((m) => m.id)) + 1 : 1;
    setMedicines([
      ...medicines,
      { id: nextId, medicineId: '', name: '', prescribedQuantity: '', dosage: '', usage: '' },
    ]);
  };

  const handleRemoveMedicine = (id) => {
    setMedicines(medicines.filter((m) => m.id !== id));
  };

  const handleMedicineChange = (id, field, value) => {
    setMedicines(medicines.map((m) => (m.id === id ? { ...m, [field]: value } : m)));
  };

  const handleSubmit = async (e) => {
    e.preventDefault();

    if (medicines.length === 0) {
      setAlert({ type: 'error', message: 'Vui lòng kê ít nhất 1 loại thuốc!' });
      return;
    }

    const hasEmpty = medicines.some((m) => !m.medicineId || !m.prescribedQuantity || !m.dosage);
    if (hasEmpty) {
      setAlert({ type: 'error', message: 'Vui lòng điền đầy đủ thuốc, số lượng và liều dùng!' });
      return;
    }

    setIsSubmitting(true);

    try {
      const payload = {
        FormId: formIdParam,
        Medicines: medicines.map((m) => ({
          MedicineId: m.medicineId?.toString() || '',
          Dosage: m.dosage || '',
          PrescribedQuantity: parseInt(m.prescribedQuantity, 10) || 0,
        })),
      };

      await apiClient.post('/api/v1/prescription', payload);

      window.open(`/print-prescription?formId=${formIdParam}`, '_blank');

      setAlert({ 
        type: 'success', 
        message: 'Kê đơn thành công! Đang chuyển hướng về trang quản lý lịch khám...' 
      });

      setTimeout(() => {
        navigate('/page-appointment-management'); 
      }, 1000);

    } catch (error) {
      const errorMsg =
        error.response?.data?.error?.message ||
        error.response?.data?.message ||
        'Lỗi khi kê đơn thuốc. Vui lòng thử lại!';
      setAlert({ type: 'error', message: errorMsg });
      setIsSubmitting(false);
    }
  };

  return (
    <div className="cp-layout-wrapper">
      <div className="cp-sidebar">
        <h3 className="cp-sidebar-title">Thông tin khám bệnh</h3>
        {loadingInfo ? (
          <p className="cp-loading-text">Đang tải dữ liệu...</p>
        ) : !examInfo ? (
          <p className="cp-error-text">Không tải được thông tin phiếu khám.</p>
        ) : (
          <div className="cp-info-list">
            <div className="cp-info-item">
              <label>Bệnh nhân:</label>
              <span>{examInfo.patientName || examInfo.fullName || 'Chưa cập nhật'}</span>
            </div>
            <div className="cp-info-item">
              <label>Chẩn đoán:</label>
              <span className="cp-highlight">{examInfo.diagnosis || examInfo.Diagnosis || 'Không có'}</span>
            </div>
          </div>
        )}

        <div className="cp-med-picker-section">
          <h3 className="cp-sidebar-title" style={{ fontSize: '15px' }}>
            Kho thuốc (Bấm để thêm)
          </h3>
          <div className="cp-med-picker-list">
            {availableMedicines.map((med, idx) => (
              <div
                key={idx}
                className="cp-med-picker-item"
                onClick={() => handleSelectMedicineFromList(med)}
                style={{ opacity: isSubmitting ? 0.5 : 1, cursor: isSubmitting ? 'not-allowed' : 'pointer' }}
              >
                <span className="cp-med-picker-name">{med.name || med.Name || med.medicineName}</span>
                <button type="button" className="cp-med-picker-btn" disabled={isSubmitting}>
                  +
                </button>
              </div>
            ))}
            {!loadingInfo && availableMedicines.length === 0 && (
              <p className="cp-loading-text">Chưa có thuốc trong kho.</p>
            )}
          </div>
        </div>
      </div>

      <div className="cp-main-content">
        <div className="cp-card">
          <div className="cp-header">
            <h2 className="cp-title">Kê Đơn Thuốc</h2>
            <span className="cp-badge">Mã Phiếu: {formIdParam || 'Trống'}</span>
          </div>
          <p className="cp-subtitle">Thêm thuốc, liều lượng và cách sử dụng cho bệnh nhân.</p>

          {alert.message && (
            <Alert type={alert.type} message={alert.message} onClose={() => setAlert({ type: '', message: '' })} />
          )}

          <form onSubmit={handleSubmit} className="cp-form">
            <div className="cp-medicines-list">
              {medicines.map((med, index) => (
                <div key={med.id} className="cp-medicine-row">
                  <div className="cp-med-header">
                    <span className="cp-med-index">Thuốc số #{index + 1}</span>
                    <button
                      type="button"
                      onClick={() => handleRemoveMedicine(med.id)}
                      className="cp-btn-remove"
                      disabled={isSubmitting}
                      style={{ opacity: isSubmitting ? 0.5 : 1, cursor: isSubmitting ? 'not-allowed' : 'pointer' }}
                    >
                      ✕ Xóa
                    </button>
                  </div>

                  <div className="cp-med-inputs">
                    <div className="cp-form-group flex-2">
                      <label>Tên thuốc</label>
                      <input
                        type="text"
                        value={med.name}
                        placeholder="Chọn từ kho bên trái ⬅️"
                        readOnly
                        style={{ backgroundColor: '#f1f5f9', cursor: 'not-allowed' }}
                        required
                      />
                    </div>

                    <div className="cp-form-group flex-1">
                      <label>Số lượng</label>
                      <input
                        type="number"
                        value={med.prescribedQuantity}
                        onChange={(e) => handleMedicineChange(med.id, 'prescribedQuantity', e.target.value)}
                        placeholder="0"
                        required
                        disabled={isSubmitting}
                      />
                    </div>
                    <div className="cp-form-group flex-2">
                      <label>Liều dùng</label>
                      <input
                        type="text"
                        value={med.dosage}
                        onChange={(e) => handleMedicineChange(med.id, 'dosage', e.target.value)}
                        placeholder="VD: Ngày 2 lần"
                        required
                        disabled={isSubmitting}
                      />
                    </div>
                    <div className="cp-form-group flex-2">
                      <label>Cách dùng</label>
                      <input
                        type="text"
                        value={med.usage}
                        onChange={(e) => handleMedicineChange(med.id, 'usage', e.target.value)}
                        placeholder="VD: Uống sau ăn"
                        disabled={isSubmitting}
                      />
                    </div>
                  </div>
                </div>
              ))}

              {medicines.length === 0 && (
                <div style={{ textAlign: 'center', padding: '20px', color: '#94a3b8', fontStyle: 'italic' }}>
                  Đơn thuốc đang trống. Hãy bấm chọn thuốc ở danh sách bên trái.
                </div>
              )}
            </div>

            <button
              type="button"
              className="cp-btn-add"
              onClick={handleAddMedicine}
              disabled={isSubmitting}
              style={{ opacity: isSubmitting ? 0.5 : 1, cursor: isSubmitting ? 'not-allowed' : 'pointer' }}
            >
              + Thêm dòng trống
            </button>

            <div className="cp-form-group cp-note-group">
              <label>Lời dặn của bác sĩ</label>
              <textarea
                rows="2"
                value={note}
                onChange={(e) => setNote(e.target.value)}
                placeholder="Ghi chú thêm..."
                disabled={isSubmitting}
              ></textarea>
            </div>

            <div className="cp-actions">
              <button
                type="button"
                className="cp-btn-secondary"
                onClick={() => navigate('/page-appointment-management')}
                disabled={isSubmitting}
                style={{ opacity: isSubmitting ? 0.6 : 1, cursor: isSubmitting ? 'not-allowed' : 'pointer' }}
              >
                Bỏ qua
              </button>
              <button
                type="submit"
                className="cp-btn-primary"
                disabled={isSubmitting}
                style={{ opacity: isSubmitting ? 0.7 : 1, cursor: isSubmitting ? 'not-allowed' : 'pointer' }}
              >
                {isSubmitting ? '⏳ Đang lưu...' : 'Lưu đơn thuốc'}
              </button>
            </div>
          </form>
        </div>
      </div>

      <div className="cp-history-sidebar">
        <div className="cp-history-section">
          <h3 className="cp-sidebar-title">Lịch sử khám bệnh</h3>
          <div className="cp-history-list">
            {!loadingInfo && examHistory.length === 0 ? (
              <p className="cp-error-text">Chưa có lịch sử khám.</p>
            ) : (
              examHistory.map((item, index) => {
                const meds = item.medicines || item.Medicines || [];
                const currentFormId = item.formId || item.FormId;

                return (
                  <div key={index} className="cp-history-item" style={{ paddingBottom: '15px' }}>
                    <div className="cp-history-header">
                      <span className="cp-history-date">
                        📅{' '}
                        {formatDisplayDate(
                          item.examinationDate || item.ExaminationDate || item.appointmentDate || item.createdDate
                        )}
                      </span>
                      <span className="cp-history-id">{currentFormId}</span>
                    </div>
                    <div className="cp-history-body">
                      <p>
                        <strong>Chẩn đoán:</strong> {item.diagnosis || item.Diagnosis || 'Không rõ'}
                      </p>
                      <p>
                        <strong>Chỉ định cận lâm sàng:</strong>{' '}
                        {item.labTestRequest || item.LabTestRequest || 'Không có'}
                      </p>

                      {meds.length > 0 && (
                        <div
                          style={{
                            marginTop: '8px',
                            padding: '10px',
                            backgroundColor: '#f8fafc',
                            borderRadius: '6px',
                            border: '1px dashed #cbd5e1',
                          }}
                        >
                          <strong style={{ fontSize: '13px', color: '#0284c7' }}>Đơn thuốc:</strong>
                          <ul style={{ margin: '5px 0 0 20px', padding: 0, fontSize: '13px', color: '#475569' }}>
                            {meds.map((m, i) => (
                              <li key={i}>
                                {m.medicineName || m.MedicineName} (SL: {m.prescribedQuantity || m.PrescribedQuantity})
                              </li>
                            ))}
                          </ul>
                        </div>
                      )}

                      <button
                        type="button"
                        onClick={() => window.open(`/print-prescription?formId=${currentFormId}`, '_blank')}
                        style={{
                          marginTop: '12px',
                          padding: '6px 12px',
                          backgroundColor: '#e2e8f0',
                          color: '#334155',
                          border: 'none',
                          borderRadius: '4px',
                          cursor: 'pointer',
                          fontSize: '12px',
                          fontWeight: '600',
                        }}
                      >
                        🖨️ In đơn này
                      </button>
                    </div>
                  </div>
                );
              })
            )}
          </div>
        </div>
      </div>
    </div>
  );
}