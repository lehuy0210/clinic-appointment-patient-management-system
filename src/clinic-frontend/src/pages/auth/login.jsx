import { useState } from 'react';
import { useNavigate, Link } from 'react-router-dom';
import { apiClient } from '../../services/api';
import Alert from '../../components/common/alert.jsx';
import '../../css/auth/login.css';

//Tất cả do AI sinh ra
export default function Login() {
  const [form, setForm] = useState({ username: '', password: '' });
  const [errors, setErrors] = useState({});
  const [loading, setLoading] = useState(false);
  const [serverMessage, setServerMessage] = useState(null);

  const navigate = useNavigate();

  const handleChange = (e) => {
    const { name, value } = e.target;
    setForm((prev) => ({ ...prev, [name]: value }));
    if (errors[name]) setErrors((prev) => ({ ...prev, [name]: null }));
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    setServerMessage(null);

    const newErrors = {};
    if (!form.username.trim()) newErrors.username = 'Vui lòng nhập tên đăng nhập';
    if (!form.password) newErrors.password = 'Vui lòng nhập mật khẩu';

    if (Object.keys(newErrors).length > 0) {
      setErrors(newErrors);
      return;
    }

    try {
      setLoading(true);
      const response = await apiClient.post('/api/v1/users/login', form);
      const resData = response.data;

      const detailsArray = resData?.success?.details || resData?.Success?.Details || [];

      const getValueByField = (fieldName) => {
        const item = detailsArray.find((d) => d.field === fieldName || d.Field === fieldName);
        return item ? item.issue || item.Issue : null;
      };

      const userData = {
        id: getValueByField('id'),
        username: getValueByField('username') || form.username,
        roleId: getValueByField('roleId'),
      };

      localStorage.setItem('user', JSON.stringify(userData));

      const successMessage = resData?.success?.message || resData?.Success?.Message || 'Đăng nhập thành công.';

      sessionStorage.setItem(
        'toastMessage',
        JSON.stringify({
          type: 'success',
          text: successMessage,
        })
      );

      navigate('/home');
    } catch (err) {
      const errorData = err.response?.data;
      const apiErrorMessage = errorData?.error?.message || errorData?.message || errorData;

      setServerMessage({
        type: 'error',
        text: typeof apiErrorMessage === 'string' ? apiErrorMessage : 'Tên đăng nhập hoặc mật khẩu không chính xác.',
      });
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="auth-container">
      <div className="auth-card">
        <div className="auth-header">
          <h2>Đăng nhập hệ thống</h2>
          <p>Hệ thống Quản lý Phòng khám</p>
        </div>

        <Alert
          type={serverMessage?.type || 'error'}
          message={serverMessage?.text}
          onClose={() => setServerMessage(null)}
        />

        <form onSubmit={handleSubmit}>
          <div className="form-group">
            <label>Tên đăng nhập</label>
            <input
              type="text"
              name="username"
              className="form-input"
              value={form.username}
              onChange={handleChange}
              autoComplete="username"
              placeholder="Nhập tên đăng nhập"
            />
            {errors.username && <span className="error-text">{errors.username}</span>}
          </div>

          <div className="form-group">
            <label>Mật khẩu</label>
            <input
              type="password"
              name="password"
              className="form-input"
              value={form.password}
              onChange={handleChange}
              autoComplete="current-password"
              placeholder="Nhập mật khẩu"
            />
            {errors.password && <span className="error-text">{errors.password}</span>}
          </div>

          <button type="submit" className="auth-button" disabled={loading}>
            {loading ? 'Đang xử lý...' : 'Đăng nhập'}
          </button>
        </form>

        <div className="auth-footer">
          Chưa có tài khoản? <Link to="/register">Đăng ký ngay</Link>
        </div>
      </div>
    </div>
  );
}
