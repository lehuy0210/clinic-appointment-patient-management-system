import { useState, useEffect } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import { apiClient } from '../../services/api';
import PatientRecordDetail from '../../components/patients/patient-record-detail';

import Navbar from '../../components/common/navbar';
import Footer from '../../components/common/footer';

export default function PatientRecord() {
  const { id } = useParams();
  const navigate = useNavigate();

  const [record, setRecord] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);

  useEffect(() => {
    const token =
      localStorage.getItem('token') ||
      localStorage.getItem('accessToken') ||
      localStorage.getItem('userToken') ||
      localStorage.getItem('user');

    if (!token) {
      navigate('/login');
      return;
    }

    const fetchPatientRecord = async () => {
      try {
        setLoading(true);
        setError(null);

        const endpoint = id ? `/api/v1/patients/${id}` : '/api/v1/patients';
        const response = await apiClient.get(endpoint);

        setRecord(response.data.dataReponse);
      } catch (err) {
        const statusCode = err.response?.status;
        const errorCode = err.response?.data?.error?.code;

        if (statusCode === 404 || errorCode === 'NOT_FOUND') {
          navigate('/create-patient-record', { replace: true });
          return;
        }

        const errorMessage =
          err.response?.data?.error?.message ||
          err.response?.data?.message ||
          'Không thể tải hồ sơ bệnh án. Vui lòng thử lại sau.';

        setError(errorMessage);
      } finally {
        setLoading(false);
      }
    };

    fetchPatientRecord();
  }, [id, navigate]);

  const renderContent = () => {
    if (loading) {
      return (
        <div style={{ padding: '80px', textAlign: 'center' }}>
          <div className="loading-state">Đang tải thông tin hồ sơ...</div>
        </div>
      );
    }

    if (error) {
      return (
        <div style={{ padding: '80px', textAlign: 'center' }}>
          <div className="error-state">{error}</div>
        </div>
      );
    }

    if (!record) return null;
    return <PatientRecordDetail key={record.id} record={record} />;
  };

  return (
    <div
      className="page-layout"
      style={{ backgroundColor: '#f9fafb', minHeight: '100vh', display: 'flex', flexDirection: 'column' }}
    >
      <Navbar />
      <main style={{ flex: 1 }}>{renderContent()}</main>
      <Footer />
    </div>
  );
}
