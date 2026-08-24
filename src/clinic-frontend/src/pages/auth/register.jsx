import { useState } from 'react';
import { useNavigate, Link } from 'react-router-dom';
import { apiClient } from '../../services/api';
import Alert from '../../components/common/alert.jsx';
import '../../css/auth/register.css';

export default function Register() {
  const [form, setForm] = useState({ username: '', password: '', confirmPassword: '' });
  const [errors, setErrors] = useState({});
  const [loading, setLoading] = useState(false);
  const [serverMessage, setServerMessage] = useState(null);

  const navigate = useNavigate();

  const handleChange = (e) => {
    const { name, value } = e.target;
    setForm((prev) => ({ ...prev, [name]: value }));
    if (errors[name]) setErrors((prev) => ({ ...prev, [name]: null }));
  };

  const validate = () => {
    const newErrors = {};
    if (!form.username.trim()) newErrors.username = 'Vui lòng nhập tên đăng nhập';
    if (!form.password) newErrors.password = 'Vui lòng nhập mật khẩu';
    if (form.password !== form.confirmPassword) {
      newErrors.confirmPassword = 'Mật khẩu xác nhận không khớp';
    }
    return newErrors;
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    setServerMessage(null);

    const newErrors = validate();
    if (Object.keys(newErrors).length > 0) {
      setErrors(newErrors);
      return;
    }

    try {
      setLoading(true);
      const payload = { username: form.username, password: form.password };

      await apiClient.post('/api/v1/users/register', payload);

      const loginResponse = await apiClient.post('/api/v1/users/login', {
        username: form.username,
        password: form.password,
      });

      const resData = loginResponse.data;

      const token = resData?.token || resData?.accessToken || resData?.data?.token;
      const userData = resData?.user || resData?.data || { username: form.username };

      if (token) {
        localStorage.setItem('token', token);
      }
      localStorage.setItem('user', JSON.stringify(userData));

      sessionStorage.setItem(
        'toastMessage',
        JSON.stringify({
          type: 'success',
          text: 'Đăng ký và đăng nhập thành công. Vui lòng tạo hồ sơ bệnh nhân!',
        })
      );

      navigate('/create-patient-record');
    } catch (err) {
      const errorData = err.response?.data;
      const apiErrorMessage = errorData?.error?.message || errorData?.message || 'Đăng ký thất bại.';

      setServerMessage({
        type: 'error',
        text: typeof apiErrorMessage === 'string' ? apiErrorMessage : 'Đăng ký thất bại.',
      });
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="auth-container">
      <div className="auth-card">
        <div className="auth-header">
          <h2>Đăng ký tài khoản</h2>
          <p>Tạo tài khoản mới để sử dụng hệ thống</p>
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
              autoComplete="new-password"
              placeholder="Nhập mật khẩu"
            />
            {errors.password && <span className="error-text">{errors.password}</span>}
          </div>

          <div className="form-group">
            <label>Xác nhận mật khẩu</label>
            <input
              type="password"
              name="confirmPassword"
              className="form-input"
              value={form.confirmPassword}
              onChange={handleChange}
              autoComplete="new-password"
              placeholder="Nhập lại mật khẩu"
            />
            {errors.confirmPassword && <span className="error-text">{errors.confirmPassword}</span>}
          </div>

          <button type="submit" className="auth-button" disabled={loading}>
            {loading ? 'Đang xử lý...' : 'Đăng ký'}
          </button>
        </form>

        <div className="auth-footer">
          Đã có tài khoản? <Link to="/login">Đăng nhập ngay</Link>
        </div>
      </div>
    </div>
  );
}
