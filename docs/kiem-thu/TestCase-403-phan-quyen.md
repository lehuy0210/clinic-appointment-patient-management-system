# Phụ lục: Các testcase phân quyền trả HTTP 403

- Ngày chạy: 2026-09-06
- API: `http://localhost:5285`
- Phạm vi: chỉ ghi các request trong các file `.http` có kết quả thực tế HTTP `403`.
- Cách xác thực: JWT HS256 đúng `Jwt__Key`, issuer, audience và role của Docker.
- Tổng số testcase ghi nhận: **24**.

| Mã TC                         | Chức năng / UC        | Mục tiêu                                        | Tiền điều kiện             | Dữ liệu đầu vào               | Các bước                            | Kết quả mong đợi | Kết quả thực tế | Trạng thái |
| ----------------------------- | --------------------- | ----------------------------------------------- | -------------------------- | ----------------------------- | ----------------------------------- | ---------------: | --------------: | ---------- |
| TC-UPDATEPASSWORD-003         | Quản lý tài khoản     | Bác sĩ không được đổi mật khẩu Admin            | Đăng nhập role VT-02       | id=1, mật khẩu mới            | PATCH `/users/password`             |              403 |             403 | Pass       |
| TC-UPDATEPASSWORD-004         | Quản lý tài khoản     | Bệnh nhân không được đổi mật khẩu Admin         | Đăng nhập role VT-04       | id=1, mật khẩu mới            | PATCH `/users/password`             |              403 |             403 | Pass       |
| TC-DELETEACCOUNT-003          | Quản lý tài khoản     | Lễ tân không được xóa tài khoản                 | Đăng nhập role VT-03       | id=6, isActive=false          | DELETE `/users`                     |              403 |             403 | Pass       |
| TC-DELETEACCOUNT-004          | Quản lý tài khoản     | Bệnh nhân không được xóa tài khoản              | Đăng nhập role VT-04       | id=6, isActive=false          | DELETE `/users`                     |              403 |             403 | Pass       |
| TC-UPDATE-APPOINTMENT-006     | Cập nhật lịch khám    | Bệnh nhân không được gọi API lễ tân             | Đăng nhập role VT-04       | LH-002, BN-1, TS-04           | PUT `/appointments/update`          |              403 |             403 | Pass       |
| TC-UPDATE-APPOINTMENT-007     | Cập nhật lịch khám    | Bác sĩ không được gọi API lễ tân                | Đăng nhập role VT-02       | LH-002, BN-1, TS-04           | PUT `/appointments/update`          |              403 |             403 | Pass       |
| TC-CONFIRM-APPOINTMENT-005    | Xác nhận lịch         | Bệnh nhân không được xác nhận lịch              | Đăng nhập role VT-04       | LH-002 -> S-02                | PATCH `/appointments`               |              403 |             403 | Pass       |
| TC-CONFIRM-APPOINTMENT-006    | Xác nhận lịch         | Bác sĩ không được thao tác lịch của bác sĩ khác | Đăng nhập role VT-02       | LH-007 -> S-03                | PATCH `/appointments`               |              403 |             403 | Pass       |
| TC-CANCEL-APPOINTMENT-005     | Hủy lịch              | Bệnh nhân không được hủy lịch                   | Đăng nhập role VT-04       | LH-002                        | PUT `/appointments/cancel`          |              403 |             403 | Pass       |
| TC-CANCEL-APPOINTMENT-006     | Hủy lịch              | Bác sĩ không được hủy lịch                      | Đăng nhập role VT-02       | LH-002                        | PUT `/appointments/cancel`          |              403 |             403 | Pass       |
| TC-CREATE-ExaminationForm-004 | Phiếu khám            | Bác sĩ không được ghi phiếu của bác sĩ khác     | Đăng nhập role VT-02, BS-2 | LH-003                        | POST `/Examination`                 |              403 |             403 | Pass       |
| TC-CREATE-ExaminationForm-005 | Phiếu khám            | Lễ tân không được ghi phiếu khám                | Đăng nhập role VT-03       | LH-009                        | POST `/Examination`                 |              403 |             403 | Pass       |
| TC-CREATE-ExaminationForm-006 | Phiếu khám            | Bệnh nhân không được ghi phiếu khám             | Đăng nhập role VT-04       | LH-009                        | POST `/Examination`                 |              403 |             403 | Pass       |
| TC-Create-Prescription-007    | Kê đơn thuốc          | Bệnh nhân không được kê đơn                     | Đăng nhập role VT-04       | PK-002, MED021                | POST `/Prescription`                |              403 |             403 | Pass       |
| TC-SAVE-PATIENT-016           | Hồ sơ bệnh nhân       | Bác sĩ không được cập nhật hồ sơ bệnh nhân      | Đăng nhập role VT-02       | patient id=7, thông tin hồ sơ | PUT `/patients/7`                   |              403 |             403 | Pass       |
| TC-GET-PatientRecord-003      | Xem hồ sơ bệnh nhân   | Bác sĩ không được gọi API hồ sơ                 | Đăng nhập role VT-02       | patient id=5                  | GET `/patients/5`                   |              403 |             403 | Pass       |
| TC-GET-PatientAppointment-003 | Xem lịch khám         | Bác sĩ không được xem chi tiết lịch bệnh nhân   | Đăng nhập role VT-02       | LH-001                        | GET `/appointments/LH-001`          |              403 |             403 | Pass       |
| TC-GET-ALL-APPOINTMENTS-001   | Xem toàn bộ lịch khám | Bệnh nhân không được xem toàn bộ lịch           | Đăng nhập role VT-04       | Không có body                 | GET `/appointments/all`             |              403 |             403 | Pass       |
| TC-GET-ExaminationForm-004    | Xem phiếu khám        | Lễ tân không được xem phiếu khám                | Đăng nhập role VT-03       | PK-001                        | GET `/Examination/PK-001`           |              403 |             403 | Pass       |
| TC-GET-SYSTEM-LOG-002         | Nhật ký hệ thống      | Bác sĩ không được xem toàn bộ nhật ký           | Đăng nhập role VT-02       | Không có body                 | GET `/logs`                         |              403 |             403 | Pass       |
| TC-REGISTER_Specialty-002     | Lịch làm việc         | Lễ tân không được đăng ký chuyên khoa bác sĩ    | Đăng nhập role VT-03       | CK-01                         | PUT `/schedules/register-specialty` |              403 |             403 | Pass       |
| TC-REGISTER_Specialty-003     | Lịch làm việc         | Bệnh nhân không được đăng ký chuyên khoa bác sĩ | Đăng nhập role VT-04       | CK-01                         | PUT `/schedules/register-specialty` |              403 |             403 | Pass       |
| TC-WORK-SCHEDULE-010          | Lịch làm việc         | Bệnh nhân không được đăng ký lịch làm việc      | Đăng nhập role VT-04       | 2026-11-12, 08:00-11:00       | POST `/schedules`                   |              403 |             403 | Pass       |
| TC-WORK-SCHEDULE-011          | Lịch làm việc         | Lễ tân không được đăng ký lịch làm việc         | Đăng nhập role VT-03       | BS-2, 2026-11-12, 08:00-11:00 | POST `/schedules`                   |              403 |             403 | Pass       |

## Ghi chú phạm vi

Các testcase không trả `403` không được đưa vào phụ lục này, gồm các response `200`, `400`, `401`, `404`, `409` và các testcase bị bỏ qua theo phạm vi ban đầu.
