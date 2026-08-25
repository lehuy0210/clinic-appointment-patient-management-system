import { useState, useEffect, useCallback } from 'react';
import { apiClient } from '../../services/api';
import '../../css/management/system-logs.css';

export default function SystemLogList() {
  const [logs, setLogs] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);

  const [currentPage, setCurrentPage] = useState(1);
  const itemsPerPage = 10;
  const [searchQuery, setSearchQuery] = useState('');

  const fetchLogs = useCallback(async () => {
    try {
      setLoading(true);
      setError(null);
      const response = await apiClient.get('/api/v1/logs');
      const data = response.data?.DataReponse || response.data?.dataReponse || [];
      setLogs(Array.isArray(data) ? data : []);
    } catch (err) {
      setError(err.response?.data?.message || 'Không thể tải lịch sử hệ thống.');
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    // eslint-disable-next-line react-hooks/set-state-in-effect
    fetchLogs();
  }, [fetchLogs]);

  const filteredLogs = logs.filter((log) => {
    const searchLower = searchQuery.toLowerCase();
    const content = (log.Content || log.content || '').toLowerCase();
    return content.includes(searchLower);
  });

  const totalPages = Math.ceil(filteredLogs.length / itemsPerPage) || 1;
  const indexOfLastItem = currentPage * itemsPerPage;
  const indexOfFirstItem = indexOfLastItem - itemsPerPage;
  const currentLogs = filteredLogs.slice(indexOfFirstItem, indexOfLastItem);

  const formatDateTimeVN = (rawTimestamp) => {
    if (!rawTimestamp) return 'N/A';
    try {
      const cleanStr = rawTimestamp.toString().replace('T', ' ');
      const [datePart, timePart = ''] = cleanStr.split(' ');
      const dateSplits = datePart.split('-');

      if (dateSplits.length === 3) {
        const [year, month, day] = dateSplits;
        const formattedTime = timePart ? timePart.substring(0, 8) : '';
        return `${day}/${month}/${year}${formattedTime ? ' ' + formattedTime : ''}`;
      }
      return cleanStr;
    } catch {
      return rawTimestamp;
    }
  };

  if (loading) return <div className="sl-loading">Đang tải lịch sử hệ thống...</div>;
  if (error) return <div className="sl-error">{error}</div>;

  return (
    <div className="sl-container">
      <div className="sl-header">
        <h2 className="sl-title">Nhật ký Hệ thống ({filteredLogs.length})</h2>
        <input
          type="text"
          placeholder="🔍 Tìm kiếm nội dung log..."
          value={searchQuery}
          onChange={(e) => {
            setSearchQuery(e.target.value);
            setCurrentPage(1);
          }}
          style={{
            padding: '8px 16px',
            borderRadius: '20px',
            border: '1px solid #cbd5e1',
            width: '250px',
            outline: 'none',
          }}
        />
      </div>

      <div className="sl-table-wrapper">
        <table className="sl-table">
          <thead>
            <tr>
              <th>ID Log</th>
              <th>Người thao tác</th>
              <th>Chi tiết (Content)</th>
              <th>Thời gian</th>
            </tr>
          </thead>
          <tbody>
            {currentLogs.length > 0 ? (
              currentLogs.map((log, index) => {
                const logId = log.LogId || log.logId || `LOG-${index}`;
                const user = log.UserName || log.userName || 'Hệ thống';
                const content = log.Content || log.content || '-';
                const rawTimestamp = log.Timestamp || log.timestamp;
                const displayTime = formatDateTimeVN(rawTimestamp);

                return (
                  <tr key={logId}>
                    <td className="sl-log-id">#{logId}</td>
                    <td style={{ fontWeight: '500', color: '#0369a1' }}>{user}</td>
                    <td>{content}</td>
                    <td className="sl-date">{displayTime}</td>
                  </tr>
                );
              })
            ) : (
              <tr>
                <td colSpan="4" style={{ textAlign: 'center', padding: '30px' }}>
                  Không tìm thấy nhật ký hệ thống nào.
                </td>
              </tr>
            )}
          </tbody>
        </table>
      </div>

      {filteredLogs.length > 0 && (
        <div className="sl-pagination">
          <button
            className="sl-btn-page"
            disabled={currentPage === 1}
            onClick={() => setCurrentPage((prev) => prev - 1)}
          >
            Trước
          </button>
          <span className="sl-page-info">
            Trang {currentPage} / {totalPages}
          </span>
          <button
            className="sl-btn-page"
            disabled={currentPage === totalPages}
            onClick={() => setCurrentPage((prev) => prev + 1)}
          >
            Sau
          </button>
        </div>
      )}
    </div>
  );
}
