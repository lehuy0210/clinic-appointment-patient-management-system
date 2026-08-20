import Navbar from '../../components/common/navbar';
import ScheduleRegistration from '../../components/work-schedule/component-register-schedule';

export default function ScheduleRegistrationPage() {
  return (
    <div className="page-wrapper" style={{ backgroundColor: '#f4f6f8', minHeight: '100vh' }}>
      <Navbar />

      <div className="page-content" style={{ padding: '20px' }}>
        <ScheduleRegistration />
      </div>
    </div>
  );
}
