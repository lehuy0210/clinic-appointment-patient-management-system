import { useState, useEffect } from 'react';
import { apiClient } from '../../services/api';
import DatePicker from 'react-datepicker';
import 'react-datepicker/dist/react-datepicker.css';

//Tất cả do AI sinh ra
export default function AvailableSlotList({ doctorId, selectedDate, onSelectDate, selectedSlot, onSelectSlot }) {
  const [scheduleData, setScheduleData] = useState([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState(null);

  useEffect(() => {
    if (!doctorId) return;

    const fetchSlots = async () => {
      setLoading(true);
      setError(null);
      try {
        const response = await apiClient.get(`/api/available-slots?doctorId=${doctorId}`);
        const resData = response.data.dataReponse || response.data.data || response.data;
        const slotsArray = resData?.slots || resData?.Slots || (Array.isArray(resData) ? resData : []);
        setScheduleData(slotsArray);
      } catch {
        setError('Không thể tải lịch khám. Vui lòng thử lại sau.');
      } finally {
        setLoading(false);
      }
    };

    fetchSlots();
  }, [doctorId]);

  if (!doctorId) return <p className="empty-state">Vui lòng chọn bác sĩ trước.</p>;
  if (loading) return <p className="loading-state">Đang tải lịch khám...</p>;
  if (error) return <p className="error-state">{error}</p>;
  if (!Array.isArray(scheduleData) || scheduleData.length === 0) {
    return <p className="empty-state">Bác sĩ này hiện không có lịch trống trong thời gian tới.</p>;
  }

  const availableDates = [...new Set(scheduleData.map((slot) => slot.date || slot.Date))].filter(Boolean);
  const includedDateObjects = availableDates.map((dateStr) => new Date(dateStr));

  const availableSlotsForDate = selectedDate
    ? scheduleData.filter((slot) => {
        const slotDate = slot.date || slot.Date;
        return slotDate === selectedDate || slotDate?.startsWith(selectedDate);
      })
    : [];

  const handleDateChange = (date) => {
    if (!date) {
      onSelectDate('');
      onSelectSlot(null);
      return;
    }
    const year = date.getFullYear();
    const month = String(date.getMonth() + 1).padStart(2, '0');
    const day = String(date.getDate()).padStart(2, '0');
    const formatted = `${year}-${month}-${day}`;

    onSelectDate(formatted);
    onSelectSlot(null);
  };

  return (
    <div className="available-slots-container">
      <label style={{ display: 'block', marginBottom: '8px', fontWeight: '600', color: '#374151', fontSize: '14px' }}>
        Chọn ngày khám:
      </label>

      <div style={{ marginBottom: '20px' }}>
        <DatePicker
          selected={selectedDate ? new Date(selectedDate) : null}
          onChange={handleDateChange}
          includeDates={includedDateObjects}
          placeholderText="-- Chọn ngày khám --"
          dateFormat="dd/MM/yyyy"
          className="date-picker"
          wrapperClassName="date-picker-wrapper"
        />
      </div>

      {selectedDate && availableSlotsForDate.length > 0 && (
        <div>
          <label
            style={{ display: 'block', marginBottom: '10px', fontWeight: '600', color: '#374151', fontSize: '14px' }}
          >
            Chọn khung giờ:
          </label>
          <div className="slots-grid">
            {availableSlotsForDate.map((slot, index) => {
              const slotId = slot.id || slot.timeSlotId || slot.TimeSlotId || index;
              const startTime = slot.startTime || slot.StartTime;
              const endTime = slot.endTime || slot.EndTime;
              const isSelected = selectedSlot?.startTime === startTime;

              return (
                <button
                  key={slotId}
                  type="button"
                  className={`slot-btn ${isSelected ? 'active' : ''}`}
                  onClick={() => onSelectSlot({ id: slotId, startTime, endTime })}
                >
                  {startTime} {endTime ? `- ${endTime}` : ''}
                </button>
              );
            })}
          </div>
        </div>
      )}
    </div>
  );
}
