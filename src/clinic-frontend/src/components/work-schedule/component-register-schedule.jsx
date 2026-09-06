import { useState } from 'react';
import { apiClient } from '../../services/api';
import Alert from '../common/alert';
import '../../css/work-schedule/register-schedule.css';

export default function ScheduleRegistration() {
  const [specialtyId, setSpecialtyId] = useState('');
  const [specialtyLoading, setSpecialtyLoading] = useState(false);
  const [specialtyAlert, setSpecialtyAlert] = useState({ type: '', message: '' });
  const [isSpecialtyUpdated, setIsSpecialtyUpdated] = useState(false);

  const specialties = [
    { id: 'CK-01', name: 'Tim mạch' },
    { id: 'CK-02', name: 'Thần kinh' },
    { id: 'CK-03', name: 'Tiêu hóa - Gan mật' },
    { id: 'CK-04', name: 'Hô hấp' },
    { id: 'CK-05', name: 'Nội tiết' },
    { id: 'CK-06', name: 'Cơ xương khớp' },
    { id: 'CK-07', name: 'Thận - Tiết niệu' },
    { id: 'CK-08', name: 'Nhi khoa' },
    { id: 'CK-09', name: 'Sản phụ khoa' },
    { id: 'CK-10', name: 'Da liễu' },
    { id: 'CK-11', name: 'Tai Mũi Họng' },
    { id: 'CK-12', name: 'Răng Hàm Mặt' },
    { id: 'CK-13', name: 'Mắt' },
    { id: 'CK-14', name: 'Ung bướu' },
    { id: 'CK-15', name: 'Tâm thần' },
    { id: 'CK-16', name: 'Truyền nhiễm' },
    { id: 'CK-17', name: 'Chấn thương chỉnh hình' },
    { id: 'CK-18', name: 'Huyết học' },
    { id: 'CK-19', name: 'Gây mê hồi sức' },
    { id: 'CK-20', name: 'Phục hồi chức năng' },
    { id: 'CK-21', name: 'Y học cổ truyền' },
    { id: 'CK-22', name: 'Chẩn đoán hình ảnh' },
    { id: 'CK-23', name: 'Xét nghiệm' },
    { id: 'CK-24', name: 'Ngoại tổng quát' },
    { id: 'CK-25', name: 'Nội tổng quát' },
    { id: 'CK-26', name: 'Nam khoa' },
    { id: 'CK-27', name: 'Dị ứng - Miễn dịch lâm sàng' },
    { id: 'CK-28', name: 'Dinh dưỡng' },
    { id: 'CK-29', name: 'Lão khoa' },
    { id: 'CK-30', name: 'Y học thể thao' },
  ];

  const [currentDate, setCurrentDate] = useState(new Date());
  const [selectedDate, setSelectedDate] = useState(null);
  const [dayOffList, setDayOffList] = useState([]);
  const [selectMode, setSelectMode] = useState('WORK');
  const [selectedTimeSlot, setSelectedTimeSlot] = useState('');
  const [maxSlots, setMaxSlots] = useState('');
  const [scheduleLoading, setScheduleLoading] = useState(false);
  const [scheduleAlert, setScheduleAlert] = useState({ type: '', message: '' });
  const [systemWorkDates, setSystemWorkDates] = useState([]);
  const [systemDayOffs, setSystemDayOffs] = useState([]);

  const year = currentDate.getFullYear();
  const month = currentDate.getMonth();

  async function fetchMonthSchedule(targetMonth = month, targetYear = year) {
    try {
      const response = await apiClient.get(`/api/doctors/my-schedule?month=${targetMonth + 1}&year=${targetYear}`);
      const scheduleData = response.data?.dataReponse;

      if (scheduleData) {
        setSystemWorkDates(scheduleData.workDates || []);
        setSystemDayOffs(scheduleData.dayOffs || []);
      }
    } catch {
      setScheduleAlert({ type: 'error', message: 'Không thể tải lịch cũ. Vui lòng tải lại trang.' });
    }
  }

  const handleRegisterSpecialty = async (e) => {
    e.preventDefault();
    if (!specialtyId) {
      setSpecialtyAlert({ type: 'error', message: 'Vui lòng chọn chuyên khoa cần đăng ký.' });
      return;
    }

    try {
      setSpecialtyLoading(true);
      const response = await apiClient.put('/api/v1/schedules/register-specialty', {
        specialtyId: specialtyId,
      });

      setSpecialtyAlert({
        type: 'success',
        message: response.data?.success?.message || 'Đăng ký chuyên khoa thành công!',
      });
      setIsSpecialtyUpdated(true);
      fetchMonthSchedule(month, year);
    } catch (error) {
      setSpecialtyAlert({
        type: 'error',
        message: error.response?.data?.message || 'Không thể đăng ký chuyên khoa. Vui lòng thử lại.',
      });
    } finally {
      setSpecialtyLoading(false);
    }
  };

  const daysInMonth = new Date(year, month + 1, 0).getDate();
  const firstDayOfMonth = new Date(year, month, 1).getDay();
  const startDay = firstDayOfMonth === 0 ? 6 : firstDayOfMonth - 1;

  const daysArray = [];
  for (let i = 0; i < startDay; i++) daysArray.push(null);
  for (let i = 1; i <= daysInMonth; i++) daysArray.push(i);

  const handlePrevMonth = () => {
    const newDate = new Date(year, month - 1, 1);
    setCurrentDate(newDate);
    if (isSpecialtyUpdated) {
      fetchMonthSchedule(newDate.getMonth(), newDate.getFullYear());
    }
  };

  const handleNextMonth = () => {
    const newDate = new Date(year, month + 1, 1);
    setCurrentDate(newDate);
    if (isSpecialtyUpdated) {
      fetchMonthSchedule(newDate.getMonth(), newDate.getFullYear());
    }
  };

  const formatYYYYMMDD = (d) => {
    const y = d.getFullYear();
    const m = String(d.getMonth() + 1).padStart(2, '0');
    const day = String(d.getDate()).padStart(2, '0');
    return `${y}-${m}-${day}`;
  };

  const todayStr = formatYYYYMMDD(new Date());

  const maxFuture = new Date();
  maxFuture.setMonth(maxFuture.getMonth() + 2);
  const maxFutureStr = formatYYYYMMDD(maxFuture);

  const handleDateClick = (day) => {
    if (!day) return;
    const formattedDate = `${year}-${String(month + 1).padStart(2, '0')}-${String(day).padStart(2, '0')}`;

    if (selectMode === 'WORK') {
      if (systemWorkDates.includes(formattedDate)) {
        setScheduleAlert({ type: 'error', message: 'Ngày này đã được đăng ký lịch làm việc trên hệ thống.' });
        return;
      }

      setSelectedDate(formattedDate);
      setDayOffList((prev) => prev.filter((d) => d !== formattedDate));
    } else {
      if (systemDayOffs.includes(formattedDate)) {
        setScheduleAlert({ type: 'error', message: 'Ngày này đã được ghi nhận là ngày nghỉ trên hệ thống.' });
        return;
      }

      setDayOffList((prev) => {
        if (prev.includes(formattedDate)) {
          return prev.filter((d) => d !== formattedDate);
        } else {
          return [...prev, formattedDate];
        }
      });
    }
  };

  const monthNames = [
    'January',
    'February',
    'March',
    'April',
    'May',
    'June',
    'July',
    'August',
    'September',
    'October',
    'November',
    'December',
  ];

  const handleRegisterSchedule = async () => {
    if (selectMode === 'WORK' && !selectedDate) {
      setScheduleAlert({ type: 'error', message: 'Vui lòng chọn ngày làm việc trên lịch.' });
      return;
    }

    if (selectMode === 'WORK' && !selectedTimeSlot) {
      setScheduleAlert({ type: 'error', message: 'Vui lòng chọn khung giờ làm việc.' });
      return;
    }

    const selectedSlotObj = timeSlots.find((slot) => slot.id === selectedTimeSlot);

    try {
      setScheduleLoading(true);
      const payload = {
        date: selectedDate,
        dayOff: dayOffList.length > 0 ? dayOffList.join(',') : null,
        timeSlotId: selectedTimeSlot,
        startTime: selectedSlotObj ? selectedSlotObj.startTime : null,
        endTime: selectedSlotObj ? selectedSlotObj.endTime : null,
        maxSlots: maxSlots === '' ? null : Number(maxSlots),
      };

      await apiClient.post('/api/v1/schedules', payload);
      setScheduleAlert({ type: 'success', message: 'Đăng ký lịch làm việc thành công!' });

      setSelectedDate(null);
      setDayOffList([]);
      setSelectedTimeSlot('');
      setMaxSlots('');

      fetchMonthSchedule(month, year);
    } catch (error) {
      const errorMsg =
        error.response?.data?.error?.message || error.response?.data?.message || 'Có lỗi xảy ra khi đăng ký lịch.';

      setScheduleAlert({ type: 'error', message: errorMsg });
    } finally {
      setScheduleLoading(false);
    }
  };

  const timeSlots = [
    { id: 'TS-01', label: '07:30 - 08:00 (Buổi sáng)', startTime: '07:30:00', endTime: '08:00:00' },
    { id: 'TS-02', label: '08:00 - 08:30 (Buổi sáng)', startTime: '08:00:00', endTime: '08:30:00' },
    { id: 'TS-03', label: '08:30 - 09:00 (Buổi sáng)', startTime: '08:30:00', endTime: '09:00:00' },
    { id: 'TS-04', label: '09:00 - 09:30 (Buổi sáng)', startTime: '09:00:00', endTime: '09:30:00' },
    { id: 'TS-05', label: '09:30 - 10:00 (Buổi sáng)', startTime: '09:30:00', endTime: '10:00:00' },
    { id: 'TS-06', label: '10:00 - 10:30 (Buổi sáng)', startTime: '10:00:00', endTime: '10:30:00' },
    { id: 'TS-07', label: '10:30 - 11:00 (Buổi sáng)', startTime: '10:30:00', endTime: '11:00:00' },
    { id: 'TS-08', label: '11:00 - 11:30 (Buổi sáng)', startTime: '11:00:00', endTime: '11:30:00' },
    { id: 'TS-09', label: '13:30 - 14:00 (Buổi chiều)', startTime: '13:30:00', endTime: '14:00:00' },
    { id: 'TS-10', label: '14:00 - 14:30 (Buổi chiều)', startTime: '14:00:00', endTime: '14:30:00' },
    { id: 'TS-11', label: '14:30 - 15:00 (Buổi chiều)', startTime: '14:30:00', endTime: '15:00:00' },
    { id: 'TS-12', label: '15:00 - 15:30 (Buổi chiều)', startTime: '15:00:00', endTime: '15:30:00' },
    { id: 'TS-13', label: '15:30 - 16:00 (Buổi chiều)', startTime: '15:30:00', endTime: '16:00:00' },
    { id: 'TS-14', label: '16:00 - 16:30 (Buổi chiều)', startTime: '16:00:00', endTime: '16:30:00' },
    { id: 'TS-15', label: '16:30 - 17:00 (Buổi chiều)', startTime: '16:30:00', endTime: '17:00:00' },
  ];

  return (
    <div className="rs-container">
      <h2 className="rs-page-title">Quản lý lịch làm việc & Chuyên khoa</h2>

      <div
        style={{
          backgroundColor: '#fff',
          padding: '24px',
          borderRadius: '8px',
          marginBottom: '30px',
          boxShadow: '0 2px 8px rgba(0,0,0,0.05)',
        }}
      >
        <h3 style={{ marginBottom: '16px', fontSize: '18px', color: '#333' }}>1. Đăng ký chuyên khoa phụ trách</h3>
        {specialtyAlert.message && (
          <Alert
            type={specialtyAlert.type}
            message={specialtyAlert.message}
            onClose={() => setSpecialtyAlert({ type: '', message: '' })}
          />
        )}
        <form
          onSubmit={handleRegisterSpecialty}
          style={{ display: 'flex', gap: '15px', alignItems: 'center', flexWrap: 'wrap' }}
        >
          <select
            value={specialtyId}
            onChange={(e) => setSpecialtyId(e.target.value)}
            className="rs-time-select"
            style={{ flex: 1, minWidth: '250px' }}
          >
            <option value="">-- Chọn chuyên khoa --</option>
            {specialties.map((spec) => (
              <option key={spec.id} value={spec.id}>
                {spec.name} ({spec.id})
              </option>
            ))}
          </select>
          <button
            type="submit"
            className="rs-btn-confirm"
            disabled={specialtyLoading}
            style={{ backgroundColor: '#0284c7' }}
          >
            {specialtyLoading ? 'Đang xử lý...' : 'Cập nhật chuyên khoa'}
          </button>
        </form>
      </div>

      {isSpecialtyUpdated && (
        <div
          style={{
            backgroundColor: '#fff',
            padding: '24px',
            borderRadius: '8px',
            boxShadow: '0 2px 8px rgba(0,0,0,0.05)',
          }}
        >
          <h3 style={{ marginBottom: '16px', fontSize: '18px', color: '#333' }}>
            2. Đăng ký lịch làm việc & Chọn ngày nghỉ
          </h3>
          {scheduleAlert.message && (
            <Alert
              type={scheduleAlert.type}
              message={scheduleAlert.message}
              onClose={() => setScheduleAlert({ type: '', message: '' })}
            />
          )}

          <div className="rs-content">
            <div className="rs-calendar-box">
              <div className="rs-calendar-header">
                <button onClick={handlePrevMonth} className="rs-btn-month">
                  ❮
                </button>
                <span className="rs-month-title">
                  {monthNames[month]} {year}
                </span>
                <button onClick={handleNextMonth} className="rs-btn-month">
                  ❯
                </button>
              </div>

              <div className="rs-calendar-grid">
                <div className="rs-weekday-header">Mo</div>
                <div className="rs-weekday-header">Tu</div>
                <div className="rs-weekday-header">We</div>
                <div className="rs-weekday-header">Th</div>
                <div className="rs-weekday-header">Fr</div>
                <div className="rs-weekday-header">Sa</div>
                <div className="rs-weekday-header">Su</div>

                {daysArray.map((day, index) => {
                  const formattedCurrent = day
                    ? `${year}-${String(month + 1).padStart(2, '0')}-${String(day).padStart(2, '0')}`
                    : null;

                  const isWorkDate = selectedDate === formattedCurrent;
                  const isDayOff = dayOffList.includes(formattedCurrent);
                  const hasSystemWork = systemWorkDates.includes(formattedCurrent);
                  const hasSystemOff = systemDayOffs.includes(formattedCurrent);

                  const isPastOrTooFar =
                    formattedCurrent && (formattedCurrent < todayStr || formattedCurrent > maxFutureStr);

                  const isDisabled = isPastOrTooFar || hasSystemWork || hasSystemOff;

                  let cellClass = 'empty';
                  let inlineStyles = {};

                  if (day) {
                    if (isDisabled) {
                      cellClass = 'disabled-date';
                      inlineStyles = {
                        color: '#94a3b8',
                        backgroundColor: '#f1f5f9',
                        cursor: 'not-allowed',
                      };
                      if (hasSystemWork) cellClass += ' has-system-work';
                      if (hasSystemOff) cellClass += ' has-system-off';
                    } else {
                      cellClass = 'clickable';
                      if (isWorkDate) cellClass += ' selected-work';
                      if (isDayOff) cellClass += ' selected-off';

                      if (formattedCurrent === todayStr && !isWorkDate && !isDayOff) {
                        inlineStyles = { border: '2px solid #0284c7', fontWeight: 'bold', color: '#0284c7' };
                      }
                    }
                  }

                  return (
                    <div
                      key={index}
                      className={`rs-day-cell ${cellClass}`}
                      style={inlineStyles}
                      onClick={() => !isDisabled && handleDateClick(day)}
                    >
                      <span>{day || ''}</span>

                      {day && hasSystemWork && !isWorkDate && <div className="dot-indicator work-dot"></div>}
                      {day && hasSystemOff && !isDayOff && (
                        <div className="dot-indicator off-dot" style={{ backgroundColor: '#ef4444' }}></div>
                      )}
                    </div>
                  );
                })}
              </div>
            </div>

            <div className="rs-form-box">
              <div className="rs-mode-selector">
                <label className="rs-mode-label">Thao tác trên lịch:</label>
                <div className="rs-radio-group">
                  <label className="rs-radio-item">
                    <input
                      type="radio"
                      value="WORK"
                      checked={selectMode === 'WORK'}
                      onChange={() => setSelectMode('WORK')}
                    />
                    <span className="rs-work-dot"></span> Đăng ký ngày làm việc
                  </label>
                  <label className="rs-radio-item">
                    <input
                      type="radio"
                      value="OFF"
                      checked={selectMode === 'OFF'}
                      onChange={() => setSelectMode('OFF')}
                    />
                    <span className="rs-off-dot"></span> Chọn ngày nghỉ
                  </label>
                </div>
              </div>

              <div className="rs-form-group" style={{ flexDirection: 'column', alignItems: 'flex-start', gap: '8px' }}>
                <label>Chọn khung giờ</label>
                <select
                  value={selectedTimeSlot}
                  onChange={(e) => setSelectedTimeSlot(e.target.value)}
                  className="rs-time-select"
                >
                  <option value="">-- Chọn khung giờ --</option>
                  {timeSlots.map((slot) => (
                    <option key={slot.id} value={slot.id}>
                      {slot.label}
                    </option>
                  ))}
                </select>
              </div>

              <div className="rs-form-group" style={{ flexDirection: 'column', alignItems: 'flex-start', gap: '8px' }}>
                <label>Số lượng nhận khám tối đa</label>
                <input
                  type="number"
                  min="1"
                  value={maxSlots}
                  onChange={(e) => setMaxSlots(e.target.value)}
                  placeholder="Ví dụ: 10, 15, 20..."
                  className="rs-time-select"
                />
              </div>

              <div className="rs-form-submit" style={{ marginTop: '10px' }}>
                <button
                  className="rs-btn-confirm"
                  onClick={handleRegisterSchedule}
                  disabled={scheduleLoading}
                  style={{ width: '100%' }}
                >
                  {scheduleLoading ? 'Đang xử lý...' : 'Xác nhận lịch làm việc'}
                </button>
              </div>
            </div>
          </div>
        </div>
      )}
    </div>
  );
}
