import { Link } from 'react-router-dom';
import '../../css/common/footer.css';

export default function Footer() {
  return (
    <footer className="footer-container">
      <div className="footer-content">
        <div className="footer-section">
          <span className="footer-brand">ClinicBooking</span>
          <p>Nền tảng quản lý đặt lịch hẹn y tế trực tuyến, giúp kết nối bệnh nhân và bác sĩ dễ dàng hơn.</p>
        </div>

        <div className="footer-section">
          <h3>Về chúng tôi</h3>
          <ul className="footer-links">
            <li>
              <Link to="#">Giới thiệu</Link>
            </li>
            <li>
              <Link to="#">Quy chế hoạt động</Link>
            </li>
            <li>
              <Link to="#">Chính sách bảo mật</Link>
            </li>
          </ul>
        </div>

        <div className="footer-section">
          <h3>Hỗ trợ khách hàng</h3>
          <ul className="footer-links">
            <li>
              <Link to="#">Câu hỏi thường gặp</Link>
            </li>
            <li>
              <Link to="#">Hướng dẫn đặt lịch</Link>
            </li>
            <li>Hotline: 1900 xxxx</li>
          </ul>
        </div>
      </div>

      <div className="footer-bottom">&copy; 2026 ClinicBooking</div>
    </footer>
  );
}
