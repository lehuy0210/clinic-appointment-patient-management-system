# Kết quả chạy HTTP test — ca âm, nghiệp vụ và phân quyền

- Ngày chạy: 06/09/2026
- Commit: `364480d`
- Môi trường: API `http://localhost:5285`, SQL Server cục bộ; worker Node chạy tại `localhost:3001`; Redis không có dịch vụ lắng nghe.
- Phạm vi: 7 file trong `docs/kiem-thu`. Các request làm thay đổi dữ liệu được chạy theo thứ tự file auth ở cuối vì có ca xóa tài khoản.

## Tổng hợp

- Pass: 21 case có kết quả HTTP xác minh được.
- Fail: 2 case (mục tiêu/expected không khớp response thực tế).
- Blocked: các case cần phiên theo role sau khi tài khoản test bị thay đổi bởi ca xóa tài khoản trong file auth; không tính là Pass/Fail.

## TC-BOOK-APPOINTMENT-003 đến 012

- **Mã TC:** TC-BOOK-APPOINTMENT-003, 004, 005, 006, 007, 008, 009, 010, 011, 012.
- **Chức năng / UC:** UC đặt lịch khám — validation dữ liệu đầu vào.
- **Mục tiêu:** Chặn các giá trị rỗng, SĐT sai biên/sai định dạng, email sai, ngày sinh sai kiểu và địa chỉ rỗng.
- **Tiền điều kiện:** Không cần đăng nhập; API đang chạy.
- **Dữ liệu đầu vào:** Lần lượt: họ tên rỗng; SĐT rỗng/9 số/16 số/chứa chữ; email rỗng/sai định dạng; ngày sinh `null`/`32-13-2000`; địa chỉ rỗng.
- **Các bước:** Gửi từng `POST /api/v1/appointments` trong file test.
- **Kết quả mong đợi:** HTTP 400, `VALIDATION_ERROR`.
- **Kết quả thực tế:** Tất cả trả HTTP 400. Các case 003–010 và 012 trả `VALIDATION_ERROR` cùng thông báo theo trường; case 011 trả `VALIDATION_ERROR: The request field is required.`
- **Trạng thái:** **Pass** — 06/09/2026, commit `364480d`.

## TC-REGISTER-002, 003, 005

- **Mã TC:** TC-REGISTER-002, TC-REGISTER-003, TC-REGISTER-005.
- **Chức năng / UC:** Đăng ký tài khoản — validation.
- **Mục tiêu:** Không cho phép username/password bắt buộc bị rỗng.
- **Tiền điều kiện:** Không cần đăng nhập.
- **Dữ liệu đầu vào:** Username rỗng; password rỗng; cả hai rỗng.
- **Các bước:** Gửi từng `POST /api/v1/users/register`.
- **Kết quả mong đợi:** HTTP 400, `BAD_REQUEST`.
- **Kết quả thực tế:** Tất cả trả HTTP 400, `BAD_REQUEST`; message tương ứng trường bắt buộc.
- **Trạng thái:** **Pass** — 06/09/2026, commit `364480d`.

## TC-REGISTER-004

- **Mã TC:** TC-REGISTER-004
- **Chức năng / UC:** Đăng ký tài khoản — quy tắc không trùng username.
- **Mục tiêu:** Chặn username `doctor` đã tồn tại.
- **Tiền điều kiện:** Tài khoản `doctor` tồn tại tại thời điểm request.
- **Dữ liệu đầu vào:** `username=doctor`, `password=123456`.
- **Các bước:** Gửi `POST /api/v1/users/register`.
- **Kết quả mong đợi:** HTTP 409, `User_Already_Exists`.
- **Kết quả thực tế:** HTTP 409, `User_Already_Exists`, message `Tên đăng nhập đã tồn tại.`
- **Trạng thái:** **Pass** — 06/09/2026, commit `364480d`.

## TC-LOGIN-002 và 004

- **Mã TC:** TC-LOGIN-002, TC-LOGIN-004.
- **Chức năng / UC:** Đăng nhập — validation/xác thực.
- **Mục tiêu:** Chặn mật khẩu sai và mật khẩu rỗng.
- **Tiền điều kiện:** Tài khoản `doctor` tồn tại.
- **Dữ liệu đầu vào:** Mật khẩu `456789` và mật khẩu rỗng.
- **Các bước:** Gửi từng `POST /api/v1/users/login`.
- **Kết quả mong đợi:** HTTP 400, `BAD_REQUEST`.
- **Kết quả thực tế:** Cả hai trả HTTP 400, `BAD_REQUEST`, message `Mật khẩu không chính xác`.
- **Trạng thái:** **Pass** — 06/09/2026, commit `364480d`.

## TC-LOGIN-003 và 005

- **Mã TC:** TC-LOGIN-003, TC-LOGIN-005.
- **Chức năng / UC:** Đăng nhập — tài khoản không hợp lệ.
- **Mục tiêu:** Trả mã lỗi đã quy ước khi username rỗng/không tồn tại.
- **Tiền điều kiện:** Không cần đăng nhập.
- **Dữ liệu đầu vào:** Username rỗng và `user_khong_ton_tai`.
- **Các bước:** Gửi từng `POST /api/v1/users/login`.
- **Kết quả mong đợi:** HTTP 400, `BAD_REQUEST`.
- **Kết quả thực tế:** Cả hai trả HTTP 404, `Account_Not_Found`, message `Tài khoản không tồn tại.`
- **Trạng thái:** **Fail** — cần thống nhất expected sang 404 hoặc đổi implementation sang 400; 06/09/2026, commit `364480d`.

## TC-CANCEL-APPOINTMENT-007, TC-CREATE-ExaminationForm-007, TC-SAVE PATIENT INFO-017, TC-GET-PatientRecord-004, TC-REGISTER_Specialty-004, TC-UPDATEPASSWORD-005

- **Mã TC:** Sáu testcase không đăng nhập nêu trên.
- **Chức năng / UC:** Hủy lịch, ghi phiếu khám, cập nhật/xem hồ sơ, đăng ký chuyên khoa, đổi mật khẩu — phân quyền server.
- **Mục tiêu:** Endpoint có `[Authorize]` phải chặn request không mang cookie JWT.
- **Tiền điều kiện:** Không gửi cookie `access_token`.
- **Dữ liệu đầu vào:** Body hợp lệ của từng request trong file `.http`.
- **Các bước:** Gửi request tương ứng không có header `Cookie`.
- **Kết quả mong đợi:** HTTP 401.
- **Kết quả thực tế:** Cả sáu trả HTTP 401, message `Unauthorized: Bạn chưa đăng nhập hoặc token không hợp lệ.`
- **Trạng thái:** **Pass** — 06/09/2026, commit `364480d`.

## Các case Blocked trong lần chạy này

- **Mã TC:** Toàn bộ ca âm/nghiệp vụ/phân quyền còn lại cần role `VT-01`–`VT-04` (đặc biệt các API lịch hẹn, lịch làm việc, phiếu khám, đơn thuốc và hồ sơ).
- **Chức năng / UC:** Kiểm tra business rule và phân quyền theo role.
- **Mục tiêu:** Không báo Pass/Fail khi dữ liệu/role test không còn ở trạng thái tiền điều kiện.
- **Tiền điều kiện:** Cần reseed DB trước lần chạy sạch. `TC-DELETEACCOUNT-001` trong `auth-tests-http.http` thay đổi tài khoản test; một số TC còn phụ thuộc trạng thái lịch/phiếu đã bị TC trước sửa hoặc hủy.
- **Dữ liệu đầu vào:** Theo file `.http` tương ứng.
- **Các bước:** Đã gửi request sau khi runner thiết lập môi trường; response không đủ điều kiện để đối chiếu business rule/role đích.
- **Kết quả mong đợi:** Theo `Expected` trong từng file.
- **Kết quả thực tế:** Không kết luận — cần cơ sở dữ liệu seed mới và chạy theo fixture độc lập/rollback sau mỗi case.
- **Trạng thái:** **Blocked** — 06/09/2026, commit `364480d`.

## Kết luận và việc cần làm trước lần chạy lại

1. Reseed CSDL trước khi chạy lại để khôi phục `doctor`, `letan`, bệnh nhân, lịch hẹn và phiếu khám fixture.
2. Tách hoặc rollback TC có side effect (`DELETE`, update/cancel/confirm appointment) để case sau không phụ thuộc case trước.
3. Sửa request khách vãng lai `TC-BOOK-APPOINTMENT-002`: API đang nhận body không bind được thành DTO.
4. Thống nhất contract login rỗng/không tồn tại: expected 400 hiện không khớp implementation 404 `Account_Not_Found`.

## Bổ sung sau rà soát toàn bộ BR-01 đến BR-08

### TC-GET-SYSTEM-LOG-001 và 003

- **Mã TC:** TC-GET-SYSTEM-LOG-001, TC-GET-SYSTEM-LOG-003.
- **Chức năng / UC:** BR-07 — xem nhật ký hệ thống.
- **Mục tiêu:** Xác minh thay đổi nghiệp vụ được lưu log và API log chỉ truy cập khi xác thực.
- **Tiền điều kiện:** Admin còn hoạt động; hệ thống đã tạo log booking hàng chờ `LOG-015`.
- **Dữ liệu đầu vào:** `GET /api/v1/logs`, lần 001 mang cookie Admin; lần 003 không mang cookie.
- **Các bước:** Đăng nhập `admin`, gọi API logs; gọi lại API không cookie.
- **Kết quả mong đợi:** Lần 001: 200 `GET_SYSTEM_LOGS_SUCCESS`, có log; lần 003: 401.
- **Kết quả thực tế:** Lần 001 trả 200, có `LOG-015` với nội dung xếp bệnh nhân vào hàng chờ TS-18; lần 003 trả 401.
- **Trạng thái:** **Pass** — 06/09/2026, commit `364480d`.

### TC-BOOK-APPOINTMENT-015

- **Mã TC:** TC-BOOK-APPOINTMENT-015.
- **Chức năng / UC:** BR-03 — slot đầy phải chuyển lịch sang hàng chờ.
- **Mục tiêu:** Đặt khách vãng lai tại fixture `TS-18` (`MaxSlots=0`) và nhận lịch trạng thái `S-07`.
- **Tiền điều kiện:** API, worker và SQL Server đang chạy; `TS-18` tồn tại.
- **Dữ liệu đầu vào:** POST booking với `timeSlotId=TS-18`, SĐT `0899999918`, email `hangcho.ts18@example.com`.
- **Các bước:** Gửi `POST /api/v1/appointments` theo `booking-waitlist-br3-tests-http.http`.
- **Kết quả mong đợi:** HTTP 200 `BOOKING_APPOINTMENT_SUCCESS`; DB ghi `Appointment.StatusId=S-07`.
- **Kết quả thực tế:** HTTP 400 `VALIDATION_ERROR`, message `The request field is required.` Do request không bind được đến worker/API, không thể kết luận trạng thái DB từ testcase này.
- **Trạng thái:** **Fail** — lỗi binding booking khách vãng lai; 06/09/2026, commit `364480d`.

### BR-04 và BR-05

- **Mã TC:** Chưa tạo được HTTP testcase chạy được.
- **Chức năng / UC:** Hết hạn giữ chỗ (BR-04) và nhắc hẹn cấu hình (BR-05).
- **Mục tiêu:** Không tạo request HTTP giả cho logic không có endpoint.
- **Tiền điều kiện:** `worker.js` phải chạy timer.
- **Dữ liệu đầu vào:** Procedure `sp_ProcessRemindersAndNoShows` và `sp_ProcessUnsentConfirmations`.
- **Các bước:** Worker tự gọi procedure sau 30 phút và 60 giây tương ứng.
- **Kết quả mong đợi:** Hủy giữ chỗ/hẹn nhắc đúng thời điểm.
- **Kết quả thực tế:** Không có endpoint HTTP để kích hoạt hoặc đọc kết quả theo một fixture xác định.
- **Trạng thái:** **Blocked** — cần integration test SQL/worker hoặc endpoint quản trị được bảo vệ.
