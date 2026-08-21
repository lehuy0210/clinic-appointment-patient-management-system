import { useState, useEffect } from 'react';
import { useNavigate, useSearchParams } from 'react-router-dom';
import { apiClient } from '../../services/api';
import Alert from '../common/alert';
import '../../css/prescriptions/create-prescription.css';

export default function CreatePrescriptionComponent() {
  const [searchParams] = useSearchParams();
  const navigate = useNavigate();
  const formIdParam = searchParams.get('formId') || '';

  const [examInfo, setExamInfo] = useState(null);
  const [examHistory, setExamHistory] = useState([]);
  const [availableMedicines, setAvailableMedicines] = useState([]);
  const [loadingInfo, setLoadingInfo] = useState(true);

  const [medicines, setMedicines] = useState([
    { id: 1, medicineId: '', name: '', prescribedQuantity: '', dosage: '', usage: '' },
  ]);
  const [note, setNote] = useState('');
  const [alert, setAlert] = useState({ type: '', message: '' });

  useEffect(() => {
    const fetchData = async () => {
      if (!formIdParam) {
        setLoadingInfo(false);
        return;
      }
      try {
        const examRes = await apiClient.get(`/api/v1/examination/${formIdParam}`);
        const examData = examRes.data || examRes;
        const currentExam = examData.dataReponse || examData.DataReponse;
        setExamInfo(currentExam);

        const medRes = await apiClient.get('/api/v1/medicines');
        const medData = medRes.data || medRes;
        let medList = medData.dataReponse || medData.DataReponse || medData.data || [];

        if (Array.isArray(medList)) {
          setAvailableMedicines(medList);
        } else {
          setAvailableMedicines([]);
        }

        const historyRes = await apiClient.get('/api/v1/examination');
        const historyData = historyRes.data || historyRes;
        let allForms = historyData.dataReponse || historyData.DataReponse || [];

        if (currentExam && Array.isArray(allForms)) {
          allForms = allForms.filter(
            (form) =>
              (form.patientId === currentExam.patientId ||
                form.fullName === currentExam.fullName ||
                form.patientName === currentExam.patientName) &&
              form.formId !== formIdParam &&
              form.FormId !== formIdParam
          );
        }
        allForms.sort(
          (a, b) => new Date(b.createdDate || b.appointmentDate) - new Date(a.createdDate || a.appointmentDate)
        );
        setExamHistory(allForms);
      } catch (error) {
        const errorMsg =
          error.response?.data?.message ||
          error.response?.data?.error?.message ||
          'Đã xảy ra lỗi khi tải dữ liệu. Vui lòng kiểm tra lại kết nối mạng!';

        setAlert({ type: 'error', message: errorMsg });
      } finally {
        setLoadingInfo(false);
      }
    };

    fetchData();
  }, [formIdParam]);

  const handleSelectMedicineFromList = (apiMed) => {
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
      // ĐÃ FIX ESLINT: Dùng ID tăng dần thay vì Date.now()
      const nextId = medicines.length > 0 ? Math.max(...medicines.map((m) => m.id)) + 1 : 1;
      setMedicines([
        ...medicines,
        { id: nextId, medicineId: medId, name: medName, prescribedQuantity: '', dosage: '', usage: '' },
      ]);
    }
  };

  const handleAddMedicine = () => {
    // ĐÃ FIX ESLINT: Dùng ID tăng dần thay vì Date.now()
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

      setAlert({ type: 'success', message: 'Kê đơn thuốc thành công! Đang chuyển hướng...' });

      setTimeout(() => {
        navigate('/page-appointment-management');
      }, 1500);
    } catch (error) {
      const errorMsg =
        error.response?.data?.message ||
        error.response?.data?.error?.message ||
        'Lỗi khi kê đơn thuốc. Vui lòng thử lại!';
      setAlert({ type: 'error', message: errorMsg });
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
              <div key={idx} className="cp-med-picker-item" onClick={() => handleSelectMedicineFromList(med)}>
                <span className="cp-med-picker-name">{med.name || med.Name || med.medicineName}</span>
                <button type="button" className="cp-med-picker-btn">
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
                    <button type="button" onClick={() => handleRemoveMedicine(med.id)} className="cp-btn-remove">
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
                      />
                    </div>
                    <div className="cp-form-group flex-2">
                      <label>Cách dùng</label>
                      <input
                        type="text"
                        value={med.usage}
                        onChange={(e) => handleMedicineChange(med.id, 'usage', e.target.value)}
                        placeholder="VD: Uống sau ăn"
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

            <button type="button" className="cp-btn-add" onClick={handleAddMedicine}>
              + Thêm dòng trống
            </button>

            <div className="cp-form-group cp-note-group">
              <label>Lời dặn của bác sĩ</label>
              <textarea
                rows="2"
                value={note}
                onChange={(e) => setNote(e.target.value)}
                placeholder="Ghi chú thêm..."
              ></textarea>
            </div>

            <div className="cp-actions">
              <button
                type="button"
                className="cp-btn-secondary"
                onClick={() => navigate('/page-appointment-management')}
              >
                Bỏ qua
              </button>
              <button type="submit" className="cp-btn-primary">
                Lưu đơn thuốc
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
              <p className="cp-error-text">Bệnh nhân chưa có lịch sử khám.</p>
            ) : (
              examHistory.map((item, index) => (
                <div key={index} className="cp-history-item">
                  <div className="cp-history-header">
                    <span className="cp-history-date">
                      📅 {item.createdDate || item.appointmentDate || 'Chưa rõ ngày'}
                    </span>
                    <span className="cp-history-id">{item.formId || item.FormId}</span>
                  </div>
                  <div className="cp-history-body">
                    <p>
                      <strong>Chẩn đoán:</strong> {item.diagnosis || item.Diagnosis}
                    </p>
                    <p>
                      <strong>Bác sĩ:</strong> {item.doctorName || item.DoctorName || 'Không rõ'}
                    </p>
                  </div>
                  <button
                    type="button"
                    className="cp-btn-view-detail"
                    onClick={() => alert('Chức năng xem đơn thuốc cũ')}
                  >
                    Xem đơn thuốc
                  </button>
                </div>
              ))
            )}
          </div>
        </div>
      </div>
    </div>
  );
}
