import { useState, useEffect } from 'react';
import { apiClient } from '../../services/api';
import DatePicker from 'react-datepicker';
import 'react-datepicker/dist/react-datepicker.css';
//Do AI sinh ra
export default function AvailableSlotList({
  doctorId,
  selectedDate,
  onSelectDate,
  selectedSlot,
  onSelectSlot
}) {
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
    return <p className="empty-state">Bác sĩ này hiện không có lịch khám trong thời gian tới.</p>;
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
          <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: '10px' }}>
            <label style={{ fontWeight: '600', color: '#374151', fontSize: '14px' }}>
              Chọn khung giờ:
            </label>
            <div style={{ fontSize: '12px', display: 'flex', gap: '12px' }}>
              <span style={{ display: 'flex', alignItems: 'center', gap: '4px' }}>
                <span style={{ width: 10, height: 10, background: '#10b981', borderRadius: '50%' }}></span> Còn chỗ
              </span>
              <span style={{ display: 'flex', alignItems: 'center', gap: '4px' }}>
                <span style={{ width: 10, height: 10, background: '#f59e0b', borderRadius: '50%' }}></span> Đăng ký chờ
              </span>
            </div>
          </div>

          <div className="slots-grid">
            {availableSlotsForDate.map((slot, index) => {
              const slotId = slot.timeSlotId || slot.TimeSlotId || slot.id || index;
              const startTime = slot.startTime || slot.StartTime;
              const endTime = slot.endTime || slot.EndTime;

              const isWaitlist = Boolean(
                slot.isFull_AllowWaitlist === 1 ||
                slot.IsFull_AllowWaitlist === 1 ||
                slot.isFull_AllowWaitlist === true ||
                slot.IsFull_AllowWaitlist === true ||
                (slot.remainingSlots !== undefined && slot.remainingSlots <= 0) ||
                (slot.RemainingSlots !== undefined && slot.RemainingSlots <= 0)
              );

              const remainingSlots = slot.remainingSlots ?? slot.RemainingSlots;
              const isSelected = selectedSlot?.id === slotId;

              return (
                <button
                  key={slotId}
                  type="button"
                  className={`slot-btn ${isSelected ? 'active' : ''} ${isWaitlist ? 'slot-waitlist' : 'slot-available'}`}
                  onClick={() =>
                    onSelectSlot({
                      id: slotId,
                      timeSlotId: slotId,
                      startTime,
                      endTime,
                      isWaitlist,
                      remainingSlots
                    })
                  }
                >
                  <span className="slot-time">
                    {startTime} {endTime ? `- ${endTime}` : ''}
                  </span>
                  <span className="slot-status-tag">
                    {isWaitlist ? 'Đăng ký chờ' : remainingSlots ? `Còn ${remainingSlots} chỗ` : 'Còn chỗ'}
                  </span>
                </button>
              );
            })}
          </div>
        </div>
      )}
    </div>
  );
}