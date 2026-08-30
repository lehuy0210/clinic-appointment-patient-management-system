import { useState, useEffect, useCallback } from 'react';
import { apiClient } from '../../services/api';
import Alert from '../common/alert';
import '../../css/management/management-account.css';

export default function AccountManagement() {
  const [accounts, setAccounts] = useState([]);
  const [loadingList, setLoadingList] = useState(true);
  const [loadingSubmit, setLoadingSubmit] = useState(false);
  const [alert, setAlert] = useState({ type: '', message: '' });

  const [currentPage, setCurrentPage] = useState(1);
  const itemsPerPage = 7;

  const [searchQuery, setSearchQuery] = useState('');

  const [formData, setFormData] = useState({
    username: '',
    password: '',
    email: '',
    role: 'VT-02',
    fullName: '',
  });

  const [passwordModal, setPasswordModal] = useState({ isOpen: false, userId: null, username: '' });
  const [newPassword, setNewPassword] = useState('');

  const fetchActiveAccounts = useCallback(async () => {
    try {
      setLoadingList(true);
      const response = await apiClient.get('/api/v1/accounts');
      const dataResponse = response.data?.dataReponse || response.data?.data || response.data;
      setAccounts(Array.isArray(dataResponse) ? dataResponse : []);
      setCurrentPage(1);
    } catch {
      setAccounts([]);
    } finally {
      setLoadingList(false);
    }
  }, []);

  useEffect(() => {
    // eslint-disable-next-line react-hooks/set-state-in-effect
    fetchActiveAccounts();
  }, [fetchActiveAccounts]);

  const filteredAccounts = accounts.filter((acc) => acc.username.toLowerCase().includes(searchQuery.toLowerCase()));

  const totalPages = Math.ceil(filteredAccounts.length / itemsPerPage) || 1;
  const indexOfLastItem = currentPage * itemsPerPage;
  const indexOfFirstItem = indexOfLastItem - itemsPerPage;
  const currentAccounts = filteredAccounts.slice(indexOfFirstItem, indexOfLastItem);

  const handleChange = (e) => {
    const { name, value } = e.target;
    setFormData((prev) => ({ ...prev, [name]: value }));
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    setAlert({ type: '', message: '' });

    if (!formData.username || !formData.password || !formData.fullName || !formData.email) {
      setAlert({ type: 'error', message: 'Vui lòng nhập đầy đủ thông tin (bao gồm cả Email).' });
      return;
    }

    try {
      setLoadingSubmit(true);
      await apiClient.post('/api/v1/accounts', formData);
      setAlert({ type: 'success', message: 'Thêm tài khoản thành công.' });

      setFormData({ username: '', password: '', email: '', role: 'VT-02', fullName: '' });
      fetchActiveAccounts();
    } catch (error) {
      const errorMsg = error.response?.data?.error?.message || 'Không thể thêm tài khoản.';
      setAlert({ type: 'error', message: errorMsg });
    } finally {
      setLoadingSubmit(false);
    }
  };

  const openPasswordModal = (id, username) => {
    setPasswordModal({ isOpen: true, userId: id, username: username });
    setNewPassword('');
  };

  const closePasswordModal = () => {
    setPasswordModal({ isOpen: false, userId: null, username: '' });
    setNewPassword('');
  };

  const submitNewPassword = async () => {
    if (!newPassword.trim()) {
      setAlert({ type: 'error', message: 'Vui lòng không để trống mật khẩu mới.' });
      return;
    }
    try {
      await apiClient.patch('/api/v1/users/password', { id: passwordModal.userId, newPassword: newPassword });
      setAlert({ type: 'success', message: `Cập nhật mật khẩu cho ${passwordModal.username} thành công.` });
      closePasswordModal();
    } catch (error) {
      const errorMsg = error.response?.data?.error?.message || 'Không thể cập nhật mật khẩu.';
      setAlert({ type: 'error', message: errorMsg });
      closePasswordModal();
    }
  };

  const handleDeleteAccount = async (id, username) => {
    if (!window.confirm(`Bạn có chắc chắn muốn xóa tài khoản "${username}" không?`)) {
      return;
    }
    try {
      await apiClient.delete('/api/v1/users', { data: { id: id } });
      setAlert({ type: 'success', message: `Xóa tài khoản ${username} thành công.` });
      fetchActiveAccounts();
    } catch (error) {
      const errorMsg = error.response?.data?.error?.message || 'Không thể xóa tài khoản.';
      setAlert({ type: 'error', message: errorMsg });
    }
  };

  return (
    <div className="am-container">
      <h2 className="am-page-title">Quản lý Tài khoản Hệ thống</h2>
      {alert.message && (
        <Alert type={alert.type} message={alert.message} onClose={() => setAlert({ type: '', message: '' })} />
      )}

      <div className="am-grid-layout">
        <div className="am-card">
          <h3 className="am-card-title">Thêm tài khoản mới</h3>
          <form onSubmit={handleSubmit}>
            <div className="am-form-group">
              <label className="am-label">Username</label>
              <input
                type="text"
                name="username"
                className="am-input"
                value={formData.username}
                onChange={handleChange}
                placeholder="Nhập username..."
              />
            </div>
            <div className="am-form-group">
              <label className="am-label">Password</label>
              <input
                type="password"
                name="password"
                className="am-input"
                value={formData.password}
                onChange={handleChange}
                placeholder="Nhập mật khẩu..."
              />
            </div>
            <div className="am-form-group">
              <label className="am-label">Họ và tên</label>
              <input
                type="text"
                name="fullName"
                className="am-input"
                value={formData.fullName}
                onChange={handleChange}
                placeholder="Nhập họ và tên..."
              />
            </div>
            <div className="am-form-group">
              <label className="am-label">Email</label>
              <input
                type="email"
                name="email"
                className="am-input"
                value={formData.email}
                onChange={handleChange}
                placeholder="Nhập địa chỉ email..."
              />
            </div>
            <div className="am-form-group">
              <label className="am-label">Vai trò</label>
              <select name="role" className="am-select" value={formData.role} onChange={handleChange}>
                <option value="VT-01">Quản trị viên</option>
                <option value="VT-02">Bác sĩ</option>
                <option value="VT-03">Lễ tân</option>
              </select>
            </div>
            <button type="submit" className="am-btn-submit" disabled={loadingSubmit}>
              {loadingSubmit ? 'Đang xử lý...' : 'Tạo tài khoản'}
            </button>
          </form>
        </div>

        <div className="am-card">
          <div className="am-card-header">
            <h3 className="am-card-title" style={{ borderBottom: 'none', marginBottom: 0, paddingBottom: 0 }}>
              Danh sách tài khoản ({filteredAccounts.length})
            </h3>
            <input
              type="text"
              className="am-input am-search-input"
              placeholder="🔍 Tìm kiếm Username..."
              value={searchQuery}
              onChange={(e) => {
                setSearchQuery(e.target.value);
                setCurrentPage(1);
              }}
            />
          </div>

          <div className="am-table-wrapper">
            {loadingList ? (
              <div className="am-loading">Đang tải danh sách tài khoản...</div>
            ) : currentAccounts.length > 0 ? (
              <table className="am-table">
                <thead>
                  <tr>
                    <th>ID</th>
                    <th>Họ tên</th>
                    <th>Username</th>
                    <th>Email</th>
                    <th>Vai trò</th>
                    <th style={{ textAlign: 'center' }}>Thao tác</th>
                  </tr>
                </thead>
                <tbody>
                  {currentAccounts.map((acc) => (
                    <tr key={acc.id}>
                      <td>{acc.id}</td>
                      <td style={{ fontWeight: '500', color: '#1e293b' }}>{acc.fullName}</td>
                      <td>{acc.username}</td>
                      <td style={{ color: '#475569' }}>{acc.email || acc.Email || '-'}</td>
                      <td>
                        <span className="am-role-badge">{acc.roleName || acc.roleId}</span>
                      </td>
                      <td style={{ textAlign: 'center' }}>
                        <div style={{ display: 'flex', justifyContent: 'center', gap: '8px' }}>
                          <button
                            className="am-btn-action am-btn-warning"
                            onClick={() => openPasswordModal(acc.id, acc.username)}
                            title="Đổi mật khẩu"
                          >
                            Đổi MK
                          </button>
                          <button
                            className="am-btn-action am-btn-danger"
                            onClick={() => handleDeleteAccount(acc.id, acc.username)}
                            title="Xóa tài khoản"
                          >
                            Xóa
                          </button>
                        </div>
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            ) : (
              <div className="am-no-data">
                {searchQuery
                  ? 'Không tìm thấy tài khoản nào khớp với từ khóa.'
                  : 'Không có tài khoản nào được tìm thấy.'}
              </div>
            )}
          </div>

          {!loadingList && filteredAccounts.length > 0 && (
            <div className="am-pagination">
              <button
                className="am-btn-page"
                disabled={currentPage === 1}
                onClick={() => setCurrentPage((prev) => prev - 1)}
              >
                Trước
              </button>
              <span className="am-page-info">
                Trang {currentPage} / {totalPages}
              </span>
              <button
                className="am-btn-page"
                disabled={currentPage === totalPages}
                onClick={() => setCurrentPage((prev) => prev + 1)}
              >
                Sau
              </button>
            </div>
          )}
        </div>
      </div>

      {passwordModal.isOpen && (
        <div className="am-modal-overlay">
          <div className="am-modal-content">
            <h3 className="am-modal-title">Đổi Mật Khẩu</h3>
            <p className="am-modal-desc">
              Nhập mật khẩu mới cho tài khoản <strong>{passwordModal.username}</strong>
            </p>
            <input
              type="password"
              className="am-input am-modal-input"
              placeholder="Nhập mật khẩu mới..."
              value={newPassword}
              onChange={(e) => setNewPassword(e.target.value)}
              autoFocus
            />
            <div className="am-modal-actions">
              <button className="am-btn-cancel" onClick={closePasswordModal}>
                Hủy
              </button>
              <button className="am-btn-confirm" onClick={submitNewPassword}>
                Xác nhận
              </button>
            </div>
          </div>
        </div>
      )}
    </div>
  );
}
