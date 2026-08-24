import { useState, useEffect } from 'react';
import { apiClient } from '../../services/api';

export default function SpecialtyList({ selectedSpecialty, onSelectSpecialty }) {
  const [specialties, setSpecialties] = useState([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState(null);

  useEffect(() => {
    const fetchSpecialties = async () => {
      setLoading(true);
      setError(null);
      try {
        const response = await apiClient.get('/api/doctors/specialties');
        // Hỗ trợ linh hoạt các cấu trúc trả về khác nhau của API Backend
        const data = response.data.dataReponse || response.data.data || response.data || [];
        setSpecialties(data);
      } catch {
        setError('Không thể tải danh sách chuyên khoa. Vui lòng thử lại sau.');
      } finally {
        setLoading(false);
      }
    };

    fetchSpecialties();
  }, []);

  if (loading) return <p className="loading-state">Đang tải danh sách chuyên khoa...</p>;
  if (error) return <p className="error-state">{error}</p>;
  if (specialties.length === 0) return <p className="empty-state">Hệ thống chưa có chuyên khoa nào.</p>;

  return (
    <div className="radio-list">
      {specialties.map((spec, index) => {
        const specId = spec.id || spec.specialtyId;
        const specName = spec.name || spec.specialtyName;

        return (
          <label key={specId || index} className="radio-item">
            <input
              type="radio"
              name="specialty"
              checked={selectedSpecialty?.id === specId}
              onChange={() => onSelectSpecialty({ id: specId, name: specName })}
            />
            {specName}
          </label>
        );
      })}
    </div>
  );
}
