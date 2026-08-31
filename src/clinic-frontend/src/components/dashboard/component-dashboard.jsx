import { useState, useEffect, useCallback } from 'react';
import { apiClient } from '../../services/api';
import Alert from '../common/alert';
import { BarChart, Bar, XAxis, YAxis, Tooltip, CartesianGrid, ResponsiveContainer } from 'recharts';

import DatePicker from 'react-datepicker';
import 'react-datepicker/dist/react-datepicker.css';

import '../../css/dashboard/dashboard.css';

export default function DashboardComponent() {
  const getInitialDates = () => {
    const now = new Date();
    const year = now.getFullYear();
    const month = String(now.getMonth() + 1).padStart(2, '0');
    const firstDay = `${year}-${month}-01`;
    const today = `${year}-${month}-${String(now.getDate()).padStart(2, '0')}`;
    return { firstDay, today };
  };

  const initialDates = getInitialDates();
  const [startDate, setStartDate] = useState(initialDates.firstDay);
  const [endDate, setEndDate] = useState(initialDates.today);
  const [selectedDoctor, setSelectedDoctor] = useState('');
  const [selectedSpecialty, setSelectedSpecialty] = useState('');

  const [dashboardData, setDashboardData] = useState({
    totalExams: 0,
    noShowRate: 0,
    returnRate: 0,
    chartData: [],
    doctors: [],
    specialties: [],
  });

  const [loading, setLoading] = useState(false);
  const [alert, setAlert] = useState({ type: '', message: '' });

  const fetchDashboardData = useCallback(async () => {
    if (!startDate || !endDate) return;

    setLoading(true);
    try {
      let url = '/api/v1/dashboard?';
      if (startDate) url += `startDate=${startDate}&`;
      if (endDate) url += `endDate=${endDate}&`;
      if (selectedDoctor) url += `doctorId=${selectedDoctor}&`;
      if (selectedSpecialty) url += `specialtyId=${selectedSpecialty}&`;

      const response = await apiClient.get(url);
      const result = response.data?.dataReponse || response.data?.DataReponse;

      if (result) {
        setDashboardData(result);
      }
    } catch (error) {
      const errorMsg = error.response?.data?.error?.message || 'Lỗi khi tải dữ liệu thống kê!';
      setAlert({ type: 'error', message: errorMsg });
    } finally {
      setLoading(false);
    }
  }, [startDate, endDate, selectedDoctor, selectedSpecialty]);

  useEffect(() => {
    // eslint-disable-next-line react-hooks/set-state-in-effect
    fetchDashboardData();
  }, [fetchDashboardData]);

  const formatDateToAPI = (date) => {
    if (!date) return '';
    const year = date.getFullYear();
    const month = String(date.getMonth() + 1).padStart(2, '0');
    const day = String(date.getDate()).padStart(2, '0');
    return `${year}-${month}-${day}`;
  };

  const formatXAxisDate = (dateStr) => {
    if (!dateStr) return '';
    const parts = dateStr.split('-');
    if (parts.length === 3) {
      return `${parts[2]}/${parts[1]}/${parts[0]}`;
    }
    return dateStr;
  };

  const handleStartDateChange = (date) => {
    const formatted = formatDateToAPI(date);
    if (endDate && formatted && formatted > endDate) {
      setAlert({ type: 'error', message: 'Ngày bắt đầu không được lớn hơn ngày kết thúc.' });
      setStartDate('');
      return;
    }
    setAlert({ type: '', message: '' });
    setStartDate(formatted);
  };

  const handleEndDateChange = (date) => {
    const formatted = formatDateToAPI(date);
    if (startDate && formatted && formatted < startDate) {
      setAlert({ type: 'error', message: 'Ngày kết thúc không được nhỏ hơn ngày bắt đầu.' });
      setEndDate('');
      return;
    }
    setAlert({ type: '', message: '' });
    setEndDate(formatted);
  };

  const isDateComplete = startDate && endDate;

  return (
    <div className="dashboard-container">
      <div className="dashboard-header">
        <h2 className="dashboard-title">Bảng thống kê lượt khám, tỷ lệ bỏ hẹn, tái khám</h2>
      </div>

      {alert.message && (
        <Alert type={alert.type} message={alert.message} onClose={() => setAlert({ type: '', message: '' })} />
      )}

      <div className="dashboard-filter-bar">
        <div className="filter-group">
          <label>Từ ngày</label>
          <DatePicker
            selected={startDate ? new Date(startDate + 'T00:00:00') : null}
            onChange={handleStartDateChange}
            dateFormat="dd/MM/yyyy"
            placeholderText="dd/mm/yyyy"
            className="custom-datepicker-input"
            isClearable
          />
        </div>

        <div className="filter-group">
          <label>Đến ngày</label>
          <DatePicker
            selected={endDate ? new Date(endDate + 'T00:00:00') : null}
            onChange={handleEndDateChange}
            dateFormat="dd/MM/yyyy"
            placeholderText="dd/mm/yyyy"
            className="custom-datepicker-input"
            isClearable
          />
        </div>

        <div className="filter-group">
          <label>Chuyên khoa</label>
          <select
            value={selectedSpecialty}
            onChange={(e) => {
              setSelectedSpecialty(e.target.value);
              setSelectedDoctor('');
            }}
          >
            <option value="">-- Tất cả chuyên khoa --</option>
            {dashboardData.specialties?.map((spec) => (
              <option key={spec.id || spec.Id} value={spec.id || spec.Id}>
                {spec.name || spec.Name}
              </option>
            ))}
          </select>
        </div>

        <div className="filter-group">
          <label>Bác sĩ</label>
          <select value={selectedDoctor} onChange={(e) => setSelectedDoctor(e.target.value)}>
            <option value="">-- Tất cả bác sĩ --</option>
            {dashboardData.doctors?.map((doc) => (
              <option key={doc.id || doc.Id} value={doc.id || doc.Id}>
                {doc.name || doc.Name}
              </option>
            ))}
          </select>
        </div>

        {loading && (
          <div
            style={{ marginLeft: 'auto', fontSize: '14px', color: '#0284c7', fontWeight: 600, paddingBottom: '8px' }}
          >
            Đang cập nhật dữ liệu...
          </div>
        )}
      </div>

      {!isDateComplete ? (
        <div
          style={{
            textAlign: 'center',
            padding: '60px 20px',
            background: '#ffffff',
            borderRadius: '12px',
            border: '1px solid #e2e8f0',
            color: '#64748b',
            fontSize: '16px',
          }}
        >
          Vui lòng chọn đầy đủ <strong>Từ ngày</strong> và <strong>Đến ngày</strong> để hiển thị thống kê.
        </div>
      ) : (
        <>
          <div className="stats-grid">
            <div className="stat-card">
              <p className="stat-title">Tổng số lượt khám</p>
              <p className="stat-value">{dashboardData.totalExams}</p>
            </div>

            <div className="stat-card warning">
              <p className="stat-title">Tỷ lệ bỏ hẹn (No-show)</p>
              <p className="stat-value">{dashboardData.noShowRate}%</p>
            </div>

            <div className="stat-card success">
              <p className="stat-title">Tỷ lệ tái khám</p>
              <p className="stat-value">{dashboardData.returnRate}%</p>
            </div>
          </div>

          <div className="chart-section">
            <h3 className="chart-title">Biểu đồ phân bố lượt khám theo thời gian</h3>
            <div style={{ width: '100%', height: 350 }}>
              {dashboardData.chartData?.length === 0 ? (
                <div style={{ textAlign: 'center', padding: '40px', color: '#94a3b8' }}>
                  Không có dữ liệu biểu đồ trong khoảng thời gian này.
                </div>
              ) : (
                <ResponsiveContainer>
                  <BarChart data={dashboardData.chartData}>
                    <CartesianGrid strokeDasharray="3 3" vertical={false} stroke="#f1f5f9" />
                    <XAxis
                      dataKey="examDate"
                      stroke="#64748b"
                      tickFormatter={formatXAxisDate}
                      tick={{ fontSize: 13 }}
                    />
                    <YAxis stroke="#64748b" allowDecimals={false} tick={{ fontSize: 13 }} />
                    <Tooltip
                      formatter={(value) => [`${value} lượt khám`, 'Số lượng']}
                      labelFormatter={(label) => `Ngày: ${formatXAxisDate(label)}`}
                    />
                    <Bar dataKey="examCount" fill="#0284c7" name="Số lượt khám" radius={[6, 6, 0, 0]} barSize={40} />
                  </BarChart>
                </ResponsiveContainer>
              )}
            </div>
          </div>
        </>
      )}
    </div>
  );
}
