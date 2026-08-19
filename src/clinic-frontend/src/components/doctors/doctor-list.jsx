import { useState, useEffect } from 'react';
import { apiClient } from '../../services/api';

export default function DoctorList({ specialtyId, selectedDoctor, onSelectDoctor }) {
  const [doctorsList, setDoctorsList] = useState([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState(null);

  useEffect(() => {
    if (!specialtyId) return;

    const fetchDoctors = async () => {
      setLoading(true);
      setError(null);
      try {
        const response = await apiClient.get(`/api/doctors?specialtyId=${specialtyId}`);
        const data = response.data.dataReponse || response.data.data || response.data || [];
        setDoctorsList(data);
      } catch {
        setError('Không thể tải danh sách bác sĩ. Vui lòng thử lại sau.');
      } finally {
        setLoading(false);
      }
    };

    fetchDoctors();
  }, [specialtyId]);

  if (!specialtyId) return <p className="empty-state">Vui lòng chọn chuyên khoa trước.</p>;
  if (loading) return <p className="loading-state">Đang tải danh sách bác sĩ...</p>;
  if (error) return <p className="error-state">{error}</p>;
  if (doctorsList.length === 0) return <p className="empty-state">Hiện chưa có bác sĩ nào thuộc chuyên khoa này.</p>;

  return (
    <div className="radio-list">
      {doctorsList.map((doc, index) => {
        const docId = doc.id || doc.doctorId;
        const docName =
          doc.fullName || doc.name || doc.doctorName || doc.userName || doc.username || `Bác sĩ #${index + 1}`;

        return (
          <label key={docId || index} className="radio-item">
            <input
              type="radio"
              name="doctor"
              checked={selectedDoctor?.id === docId}
              onChange={() => onSelectDoctor({ id: docId, fullName: docName })}
            />
            {docName}
          </label>
        );
      })}
    </div>
  );
}
