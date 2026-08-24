import { useState, useEffect } from 'react';
import { useNavigate, useSearchParams } from 'react-router-dom';
import { apiClient } from '../../services/api';
import Alert from '../common/alert';
import '../../css/examination/create-examination.css';

export default function CreateExaminationComponent() {
  const [searchParams] = useSearchParams();
  const navigate = useNavigate();

  const appointmentIdParam = searchParams.get('appointmentId') || '';

  const [formData, setFormData] = useState({
    appointmentId: appointmentIdParam,
    diagnosis: '',
    labTestRequest: '',
    labTestResult: '',
  });

  const [loading, setLoading] = useState(false);
  const [alert, setAlert] = useState({ type: '', message: '' });

  useEffect(() => {
    if (!appointmentIdParam) {
      // eslint-disable-next-line react-hooks/set-state-in-effect
      setAlert({ type: 'error', message: 'Không tìm thấy mã lịch hẹn. Vui lòng quay lại danh sách.' });
    }
  }, [appointmentIdParam]);

  const handleChange = (e) => {
    const { name, value } = e.target;
    setFormData((prev) => ({ ...prev, [name]: value }));
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    
    if (loading) return; 

    if (!formData.appointmentId) {
      setAlert({ type: 'error', message: 'Mã lịch hẹn không hợp lệ!' });
      return;
    }

    try {
      setLoading(true);
      setAlert({ type: '', message: '' });

      const response = await apiClient.post('/api/v1/examination', {
        appointmentId: formData.appointmentId,
        diagnosis: formData.diagnosis,
        labTestRequest: formData.labTestRequest,
        labTestResult: formData.labTestResult,
      });

      const details = response.data?.success?.details || response.data?.Success?.Details || [];
      const formIdObj = details.find((d) => d.field === 'formId' || d.Field === 'formId');
      const createdFormId = formIdObj ? formIdObj.issue || formIdObj.Issue : '';

      setAlert({ type: 'success', message: 'Lưu phiếu khám thành công! Đang chuyển sang kê đơn...' });

      setTimeout(() => {
        if (createdFormId) {
          navigate(`/create-prescription?formId=${createdFormId}&appointmentId=${formData.appointmentId}`);
        } else {
          navigate('/page-appointment-management');
        }
      }, 1200);
      
    } catch (error) {
      const errorMsg =
        error.response?.data?.message ||
        error.response?.data?.error?.message ||
        'Không thể lập phiếu khám. Vui lòng kiểm tra lại.';
      setAlert({ type: 'error', message: errorMsg });
      
      setLoading(false); 
    }
  };

  return (
    <div className="ce-container">
      <div className="ce-card">
        <div className="ce-header">
          <h2 className="ce-title">Lập Phiếu Khám Bệnh</h2>
          <span className="ce-badge">Mã lịch: {formData.appointmentId || 'Trống'}</span>
        </div>
        <p className="ce-subtitle">Nhập kết quả chẩn đoán và chỉ định cận lâm sàng cho bệnh nhân.</p>

        {alert.message && (
          <Alert type={alert.type} message={alert.message} onClose={() => setAlert({ type: '', message: '' })} />
        )}

        <form onSubmit={handleSubmit} className="ce-form">
          <div className="ce-form-group">
            <label className="ce-label">
              Chẩn đoán (Diagnosis) <span className="ce-required">*</span>
            </label>
            <textarea
              name="diagnosis"
              value={formData.diagnosis}
              onChange={handleChange}
              rows="3"
              required
              disabled={loading}
              className="ce-textarea"
              placeholder="Nhập kết quả chẩn đoán bệnh..."
            ></textarea>
          </div>

          <div className="ce-form-group">
            <label className="ce-label">Chỉ định xét nghiệm (Lab Test Request)</label>
            <textarea
              name="labTestRequest"
              value={formData.labTestRequest}
              onChange={handleChange}
              rows="2"
              disabled={loading} 
              className="ce-textarea"
              placeholder="Nhập yêu cầu xét nghiệm (nếu có)..."
            ></textarea>
          </div>

          <div className="ce-form-group">
            <label className="ce-label">Kết quả xét nghiệm (Lab Test Result)</label>
            <textarea
              name="labTestResult"
              value={formData.labTestResult}
              onChange={handleChange}
              rows="2"
              disabled={loading} 
              className="ce-textarea"
              placeholder="Nhập kết quả xét nghiệm (nếu có)..."
            ></textarea>
          </div>

          <div className="ce-actions">
            <button 
              type="button" 
              className="ce-btn-secondary" 
              onClick={() => navigate('/page-appointment-management')}
              disabled={loading} 
              style={{ opacity: loading ? 0.6 : 1, cursor: loading ? 'not-allowed' : 'pointer' }}
            >
              Hủy
            </button>
            <button 
              type="submit" 
              className="ce-btn-primary" 
              disabled={loading || !formData.appointmentId}
              style={{ opacity: loading ? 0.7 : 1, cursor: loading ? 'not-allowed' : 'pointer' }}
            >
              {loading ? '⏳ Đang lưu...' : 'Lưu phiếu khám'}
            </button>
          </div>
        </form>
      </div>
    </div>
  );
}