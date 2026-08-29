# Ma trận truy vết

| Req.ID | Req. Description | Testable (Y / N) | Module |  Sub-Module | Scenario IDs | Test case IDs | Defect IDs | Status | Remarks |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| FR-02 | Đăng ký | Y | AuthenticationController | Register | UC-1.2 | TC-REGISTER-001. TC-REGISTER-002, TC-REGISTER-003, TC-REGISTER-004 | N/A | Pass | Hoạt động tốt |
| FR-01 | Đăng nhập | Y | AuthenticationController | Login | UC-1.1 | TC-LOGIN-001, TC-LOGIN-002 | N/A | Pass | Hoạt động tốt |
| FR-03 | Cập nhật mật khẩu | Y | AuthenticationController | UpdatePassword | UC-1.3 | TC-UPDATEPASSWORD-001, TC-UPDATEPASSWORD-002 | N/A | Pass | Hoạt động tốt |
| FR-04 | Xóa tài khoản | Y | AuthenticationController | DeleteAccount | UC-1.4 | TC-DELETEACCOUNT-001, TC-DELETEACCOUNT-002 | N/A | Pass | Hoạt động tốt |
| FR-07 | Lưu thông tin hồ sơ | Y | PatientRecordController | SavePatientInfo, CreatePatientRecord | UC-3.1 | TC-SAVE_PATIENT_INFO-001, TC-SAVE_PATIENT_INFO-002, TC-SAVE_PATIENT_INFO-003, TC-SAVE_PATIENT_INFO-004 | N/A | Pass | Hoạt động tốt |
| FR-05 | Đăng ký chuyên khoa | Y | WorkScheduleController | RegisterSpecialty | UC-2.1 | TC-REGISTER_Specialty-001 | N/A | Pass | Hoạt động tốt |
| FR-06 | Quản lý lịch làm việc | Y | WorkScheduleController | RegisterSchedule | UC2.2 | TC-WORK-SCHEDULE-001 | N/A | Pass | Hoạt động tốt |
| FR-10 | Đặt lịch khám | Y | AppointmentController | CreateBooking | UC4.1 | TC-BOOK-APPOINTMENT-001, TC-BOOK-APPOINTMENT-002 | N/A | Pass | Hoạt động tốt |
| FR-12 | Hủy lịch khám | Y | AppointmentController | CancelAppointment | UC4.3 | TC-CANCEL-APPOINTMENT-001 | N/A | Pass | Hoạt động tốt |
| FR-13 | Cập nhật lịch khám | Y | AppointmentController | UpdateBooking | UC4.4 | TC-UPDATE-APPOINTMENT-001, TC-UPDATE-APPOINTMENT-002 | N/A | Pass | Hoạt động tốt |
| FR-09 | Xem hồ sơ khám | Y | PatientRecordController | GetPatientRecord | UC-3.3 | TC-GET-PatientRecord-001 | N/A | Pass | Hoạt động tốt |
| FR-11 | Xem lịch khám | Y | AppointmentController | GetPatientAppointment | UC-4.2 | TC-GET-PatientAppointment-001 | N/A | Pass | Hoạt động tốt |
| FR-14 | Xác nhận lịch khám | Y | AppointmentController | ConfirmAppointment | UC4.5 | TC-CONFIRM-APPOINTMENT-001, TC-CONFIRM-APPOINTMENT-002, TC-CONFIRM-APPOINTMENT-003 | N/A | Pass | Hoạt động tốt |
| FR-15 | Ghi phiếu khám | Y | ExaminationController | CreateExaminationForm | UC5.1 | TC-CREATE-ExaminationForm-001 | N/A | Pass | Hoạt động tốt |
| FR-16 | Kê đơn thuốc | Y | ExaminationController | CreatePrescription | UC-5.2 | TC-Create-Prescription-001 | N/A | Pass | Hoạt động tốt |
| FR-17 | Xem phiếu khám | Y | ExaminationController | GetExaminationForm | UC-5.3 | TC-GET-ExaminationForm-001 | N/A | Pass | Hoạt động tốt |