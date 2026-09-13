SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

USE ClinicSystem
GO

-- =========================================================
-- 0. DỌN DẸP DỮ LIỆU CŨ (Tránh xung đột khóa ngoại khi chạy lại)
-- =========================================================
DELETE FROM PrescriptionDetail;
DELETE FROM Prescription;
DELETE FROM ExaminationForm;
DELETE FROM Appointment;
DELETE FROM TimeSlot;
DELETE FROM PatientRecord;
DELETE FROM Patient;
DELETE FROM Doctor;
DELETE FROM Receptionist;
DELETE FROM Admin;
DELETE FROM SystemLog;
DELETE FROM [User];
DELETE FROM Medicine;
DELETE FROM Specialty;
DELETE FROM Status;
DELETE FROM Role;
GO

-- =========================================================
-- 1. DANH MỤC CƠ BẢN (Role, Specialty, Status)
-- =========================================================
INSERT INTO Role(RoleId, RoleName)
VALUES
(N'VT-01', N'Quản trị'),
(N'VT-02', N'Bác sĩ'),
(N'VT-03', N'Lễ tân'),
(N'VT-04', N'Bệnh nhân');

INSERT INTO Status (StatusId, StatusName) 
VALUES 
('S-01', N'Chờ xác nhận'),
('S-02', N'Đã xác nhận'),
('S-03', N'Đã khám'),
('S-04', N'Hoàn tất'),
('S-05', N'Đã hủy'),
('S-06', N'Bỏ hẹn'),
('S-07', N'Hàng chờ');

INSERT INTO Specialty(SpecialtyId, SpecialtyName) 
VALUES
    (N'CK-01', N'Tim mạch'),
    (N'CK-02', N'Thần kinh'),
    (N'CK-03', N'Tiêu hóa - Gan mật'),
    (N'CK-04', N'Hô hấp'),
    (N'CK-05', N'Nội tiết'),
    (N'CK-06', N'Cơ xương khớp'),
    (N'CK-07', N'Thận - Tiết niệu'),
    (N'CK-08', N'Nhi khoa'),
    (N'CK-09', N'Sản phụ khoa'),
    (N'CK-10', N'Da liễu'),
    (N'CK-11', N'Tai Mũi Họng'),
    (N'CK-12', N'Răng Hàm Mặt'),
    (N'CK-13', N'Mắt'),
    (N'CK-14', N'Ung bướu'),
    (N'CK-15', N'Tâm thần'),
    (N'CK-16', N'Truyền nhiễm'),
    (N'CK-17', N'Chấn thương chỉnh hình'),
    (N'CK-18', N'Huyết học'),
    (N'CK-19', N'Gây mê hồi sức'),
    (N'CK-20', N'Phục hồi chức năng'),
    (N'CK-21', N'Y học cổ truyền'),
    (N'CK-22', N'Chẩn đoán hình ảnh'),
    (N'CK-23', N'Xét nghiệm'),
    (N'CK-24', N'Ngoại tổng quát'),
    (N'CK-25', N'Nội tổng quát'),
    (N'CK-26', N'Nam khoa'),
    (N'CK-27', N'Dị ứng - Miễn dịch lâm sàng'),
    (N'CK-28', N'Dinh dưỡng'),
    (N'CK-29', N'Lão khoa'),
    (N'CK-30', N'Y học thể thao');
GO

-- =========================================================
-- 2. TÀI KHOẢN HỆ THỐNG & CHI TIẾT NGƯỜI DÙNG
-- =========================================================

-- 1. Admin
INSERT INTO [User](Username, Password, RoleId, IsActive)
VALUES (N'admin', N'$2a$11$D8QPwm7JsIWcJ8WS5WzcPeBstJCIBKahNvzZm5Mx2D011FB8QX8ci', N'VT-01', 1);
INSERT INTO Admin (AdminId, AdminName, Email, Id)
VALUES (N'AD-1', N'admin', N'admin@gmail.com', SCOPE_IDENTITY());

-- 2. Doctor (Bác sĩ chính BS-1)
INSERT INTO [User](Username, Password, RoleId, IsActive)
VALUES (N'doctor', N'$2a$11$d6GPQ74N5i1lv1EaunEC7e8r6j6Zngo7dT.Zq7ZwgUxrToCZFLfh6', N'VT-02', 1);
INSERT INTO Doctor(DoctorId, DoctorName, Email, Id, SpecialtyId, DayOff)
VALUES (N'BS-1', N'bacsi', N'bacsi@gmail.com', SCOPE_IDENTITY(), N'CK-01', N'');

-- 3. Doctor 2 (Bác sĩ phụ BS-2)
INSERT INTO [User](Username, Password, RoleId, IsActive)
VALUES (N'doctor2', N'$2a$11$d6GPQ74N5i1lv1EaunEC7e8r6j6Zngo7dT.Zq7ZwgUxrToCZFLfh6', N'VT-02', 1);
INSERT INTO Doctor(DoctorId, DoctorName, Email, Id, SpecialtyId, DayOff)
VALUES (N'BS-2', N'bacsi2', N'bacsi2@gmail.com', SCOPE_IDENTITY(), N'CK-01', N'');

-- 4. Bác sĩ bổ sung: mỗi chuyên khoa còn lại có ít nhất một bác sĩ
INSERT INTO [User](Username, Password, RoleId, IsActive)
VALUES
(N'doctor_ck02', N'$2a$11$d6GPQ74N5i1lv1EaunEC7e8r6j6Zngo7dT.Zq7ZwgUxrToCZFLfh6', N'VT-02', 1),
(N'doctor_ck03', N'$2a$11$d6GPQ74N5i1lv1EaunEC7e8r6j6Zngo7dT.Zq7ZwgUxrToCZFLfh6', N'VT-02', 1),
(N'doctor_ck04', N'$2a$11$d6GPQ74N5i1lv1EaunEC7e8r6j6Zngo7dT.Zq7ZwgUxrToCZFLfh6', N'VT-02', 1),
(N'doctor_ck05', N'$2a$11$d6GPQ74N5i1lv1EaunEC7e8r6j6Zngo7dT.Zq7ZwgUxrToCZFLfh6', N'VT-02', 1),
(N'doctor_ck06', N'$2a$11$d6GPQ74N5i1lv1EaunEC7e8r6j6Zngo7dT.Zq7ZwgUxrToCZFLfh6', N'VT-02', 1),
(N'doctor_ck07', N'$2a$11$d6GPQ74N5i1lv1EaunEC7e8r6j6Zngo7dT.Zq7ZwgUxrToCZFLfh6', N'VT-02', 1),
(N'doctor_ck08', N'$2a$11$d6GPQ74N5i1lv1EaunEC7e8r6j6Zngo7dT.Zq7ZwgUxrToCZFLfh6', N'VT-02', 1),
(N'doctor_ck09', N'$2a$11$d6GPQ74N5i1lv1EaunEC7e8r6j6Zngo7dT.Zq7ZwgUxrToCZFLfh6', N'VT-02', 1),
(N'doctor_ck10', N'$2a$11$d6GPQ74N5i1lv1EaunEC7e8r6j6Zngo7dT.Zq7ZwgUxrToCZFLfh6', N'VT-02', 1),
(N'doctor_ck11', N'$2a$11$d6GPQ74N5i1lv1EaunEC7e8r6j6Zngo7dT.Zq7ZwgUxrToCZFLfh6', N'VT-02', 1),
(N'doctor_ck12', N'$2a$11$d6GPQ74N5i1lv1EaunEC7e8r6j6Zngo7dT.Zq7ZwgUxrToCZFLfh6', N'VT-02', 1),
(N'doctor_ck13', N'$2a$11$d6GPQ74N5i1lv1EaunEC7e8r6j6Zngo7dT.Zq7ZwgUxrToCZFLfh6', N'VT-02', 1),
(N'doctor_ck14', N'$2a$11$d6GPQ74N5i1lv1EaunEC7e8r6j6Zngo7dT.Zq7ZwgUxrToCZFLfh6', N'VT-02', 1),
(N'doctor_ck15', N'$2a$11$d6GPQ74N5i1lv1EaunEC7e8r6j6Zngo7dT.Zq7ZwgUxrToCZFLfh6', N'VT-02', 1),
(N'doctor_ck16', N'$2a$11$d6GPQ74N5i1lv1EaunEC7e8r6j6Zngo7dT.Zq7ZwgUxrToCZFLfh6', N'VT-02', 1),
(N'doctor_ck17', N'$2a$11$d6GPQ74N5i1lv1EaunEC7e8r6j6Zngo7dT.Zq7ZwgUxrToCZFLfh6', N'VT-02', 1),
(N'doctor_ck18', N'$2a$11$d6GPQ74N5i1lv1EaunEC7e8r6j6Zngo7dT.Zq7ZwgUxrToCZFLfh6', N'VT-02', 1),
(N'doctor_ck19', N'$2a$11$d6GPQ74N5i1lv1EaunEC7e8r6j6Zngo7dT.Zq7ZwgUxrToCZFLfh6', N'VT-02', 1),
(N'doctor_ck20', N'$2a$11$d6GPQ74N5i1lv1EaunEC7e8r6j6Zngo7dT.Zq7ZwgUxrToCZFLfh6', N'VT-02', 1),
(N'doctor_ck21', N'$2a$11$d6GPQ74N5i1lv1EaunEC7e8r6j6Zngo7dT.Zq7ZwgUxrToCZFLfh6', N'VT-02', 1),
(N'doctor_ck22', N'$2a$11$d6GPQ74N5i1lv1EaunEC7e8r6j6Zngo7dT.Zq7ZwgUxrToCZFLfh6', N'VT-02', 1),
(N'doctor_ck23', N'$2a$11$d6GPQ74N5i1lv1EaunEC7e8r6j6Zngo7dT.Zq7ZwgUxrToCZFLfh6', N'VT-02', 1),
(N'doctor_ck24', N'$2a$11$d6GPQ74N5i1lv1EaunEC7e8r6j6Zngo7dT.Zq7ZwgUxrToCZFLfh6', N'VT-02', 1),
(N'doctor_ck25', N'$2a$11$d6GPQ74N5i1lv1EaunEC7e8r6j6Zngo7dT.Zq7ZwgUxrToCZFLfh6', N'VT-02', 1),
(N'doctor_ck26', N'$2a$11$d6GPQ74N5i1lv1EaunEC7e8r6j6Zngo7dT.Zq7ZwgUxrToCZFLfh6', N'VT-02', 1),
(N'doctor_ck27', N'$2a$11$d6GPQ74N5i1lv1EaunEC7e8r6j6Zngo7dT.Zq7ZwgUxrToCZFLfh6', N'VT-02', 1),
(N'doctor_ck28', N'$2a$11$d6GPQ74N5i1lv1EaunEC7e8r6j6Zngo7dT.Zq7ZwgUxrToCZFLfh6', N'VT-02', 1),
(N'doctor_ck29', N'$2a$11$d6GPQ74N5i1lv1EaunEC7e8r6j6Zngo7dT.Zq7ZwgUxrToCZFLfh6', N'VT-02', 1),
(N'doctor_ck30', N'$2a$11$d6GPQ74N5i1lv1EaunEC7e8r6j6Zngo7dT.Zq7ZwgUxrToCZFLfh6', N'VT-02', 1);

INSERT INTO Doctor(DoctorId, DoctorName, Email, Id, SpecialtyId, DayOff)
SELECT v.DoctorId, v.DoctorName, v.Email, u.Id, v.SpecialtyId, N''
FROM (VALUES
    (N'BS-3', N'Bác sĩ CK-02', N'doctor_ck02@gmail.com', N'doctor_ck02', N'CK-02'),
    (N'BS-4', N'Bác sĩ CK-03', N'doctor_ck03@gmail.com', N'doctor_ck03', N'CK-03'),
    (N'BS-5', N'Bác sĩ CK-04', N'doctor_ck04@gmail.com', N'doctor_ck04', N'CK-04'),
    (N'BS-6', N'Bác sĩ CK-05', N'doctor_ck05@gmail.com', N'doctor_ck05', N'CK-05'),
    (N'BS-7', N'Bác sĩ CK-06', N'doctor_ck06@gmail.com', N'doctor_ck06', N'CK-06'),
    (N'BS-8', N'Bác sĩ CK-07', N'doctor_ck07@gmail.com', N'doctor_ck07', N'CK-07'),
    (N'BS-9', N'Bác sĩ CK-08', N'doctor_ck08@gmail.com', N'doctor_ck08', N'CK-08'),
    (N'BS-10', N'Bác sĩ CK-09', N'doctor_ck09@gmail.com', N'doctor_ck09', N'CK-09'),
    (N'BS-11', N'Bác sĩ CK-10', N'doctor_ck10@gmail.com', N'doctor_ck10', N'CK-10'),
    (N'BS-12', N'Bác sĩ CK-11', N'doctor_ck11@gmail.com', N'doctor_ck11', N'CK-11'),
    (N'BS-13', N'Bác sĩ CK-12', N'doctor_ck12@gmail.com', N'doctor_ck12', N'CK-12'),
    (N'BS-14', N'Bác sĩ CK-13', N'doctor_ck13@gmail.com', N'doctor_ck13', N'CK-13'),
    (N'BS-15', N'Bác sĩ CK-14', N'doctor_ck14@gmail.com', N'doctor_ck14', N'CK-14'),
    (N'BS-16', N'Bác sĩ CK-15', N'doctor_ck15@gmail.com', N'doctor_ck15', N'CK-15'),
    (N'BS-17', N'Bác sĩ CK-16', N'doctor_ck16@gmail.com', N'doctor_ck16', N'CK-16'),
    (N'BS-18', N'Bác sĩ CK-17', N'doctor_ck17@gmail.com', N'doctor_ck17', N'CK-17'),
    (N'BS-19', N'Bác sĩ CK-18', N'doctor_ck18@gmail.com', N'doctor_ck18', N'CK-18'),
    (N'BS-20', N'Bác sĩ CK-19', N'doctor_ck19@gmail.com', N'doctor_ck19', N'CK-19'),
    (N'BS-21', N'Bác sĩ CK-20', N'doctor_ck20@gmail.com', N'doctor_ck20', N'CK-20'),
    (N'BS-22', N'Bác sĩ CK-21', N'doctor_ck21@gmail.com', N'doctor_ck21', N'CK-21'),
    (N'BS-23', N'Bác sĩ CK-22', N'doctor_ck22@gmail.com', N'doctor_ck22', N'CK-22'),
    (N'BS-24', N'Bác sĩ CK-23', N'doctor_ck23@gmail.com', N'doctor_ck23', N'CK-23'),
    (N'BS-25', N'Bác sĩ CK-24', N'doctor_ck24@gmail.com', N'doctor_ck24', N'CK-24'),
    (N'BS-26', N'Bác sĩ CK-25', N'doctor_ck25@gmail.com', N'doctor_ck25', N'CK-25'),
    (N'BS-27', N'Bác sĩ CK-26', N'doctor_ck26@gmail.com', N'doctor_ck26', N'CK-26'),
    (N'BS-28', N'Bác sĩ CK-27', N'doctor_ck27@gmail.com', N'doctor_ck27', N'CK-27'),
    (N'BS-29', N'Bác sĩ CK-28', N'doctor_ck28@gmail.com', N'doctor_ck28', N'CK-28'),
    (N'BS-30', N'Bác sĩ CK-29', N'doctor_ck29@gmail.com', N'doctor_ck29', N'CK-29'),
    (N'BS-31', N'Bác sĩ CK-30', N'doctor_ck30@gmail.com', N'doctor_ck30', N'CK-30')
) v(DoctorId, DoctorName, Email, Username, SpecialtyId)
INNER JOIN [User] u ON u.Username = v.Username;

-- 4. Receptionist (Lễ tân)
INSERT INTO [User](Username, Password, RoleId, IsActive)
VALUES (N'letan', N'$2a$11$nq7IVWiNp8gcqa31VOgmIOaN8UL7SZ3BoIDHP.fmwYJoSXckh1Gcy', N'VT-03', 1);
INSERT INTO Receptionist(ReceptionistId, ReceptionistName, Email, Id)
VALUES (N'LT-1', N'letan', N'letan@gmail.com', SCOPE_IDENTITY());

-- 5. Patient 1 (nguyenvana)
INSERT INTO [User](Username, Password, RoleId, IsActive) 
VALUES (N'nguyenvana', N'$2a$11$VnvGnm9.gm28mg2ediLgmut.gjBXi/whGoQQvz.rCnC0x6QMhr5VW', N'VT-04', 1);
INSERT INTO Patient(PatientId, FullName, Email, PhoneNumber, MedicalHistory, Gender, Address, DateOfBirth, Allergies, Id)
VALUES (N'BN-1', N'Nguyen Van A', N'nguyenvana@gmail.com', N'0901111111', N'Khoe manh', N'Nam', N'TP. Hồ Chí Minh', '2000-01-01', N'Khong', SCOPE_IDENTITY());

INSERT INTO PatientRecord(RecordId, PatientId, CreatedDate, IsActive)
VALUES (N'HSBN-1', N'BN-1', GETDATE(), 1);

-- 6. Patient 2 (patienttwo)
INSERT INTO [User](Username, Password, RoleId, IsActive)
VALUES (N'patienttwo', N'$2a$11$VnvGnm9.gm28mg2ediLgmut.gjBXi/whGoQQvz.rCnC0x6QMhr5VW', N'VT-04', 1);
INSERT INTO Patient(PatientId, Id, FullName, Email, PhoneNumber, MedicalHistory, Gender, Address, DateOfBirth, Allergies)
VALUES (N'BN-2', SCOPE_IDENTITY(), N'Nguyen Van B', N'patienttwo@gmail.com', N'0902222222', N'Khong co', N'Nam', N'Da Nang', '1998-05-10', N'Khong');

INSERT INTO PatientRecord(RecordId, PatientId, CreatedDate, IsActive)
VALUES (N'HSBN-2', N'BN-2', GETDATE(), 1);

INSERT INTO [User](Username, Password, RoleId, IsActive) 
VALUES (N'noredirect', N'$2a$11$VnvGnm9.gm28mg2ediLgmut.gjBXi/whGoQQvz.rCnC0x6QMhr5VW', N'VT-04', 1);

INSERT INTO Patient(PatientId, Id, FullName, Email, PhoneNumber, MedicalHistory, Gender, Address, DateOfBirth, Allergies)
VALUES (N'BN-7', SCOPE_IDENTITY(), N'No Redirect Patient', N'noredirect@gmail.com', N'0903333333', N'Không', N'Nam', N'TP.HCM', '2001-01-01', N'Không');
GO

-- 7. Inactive User (Tài khoản bị vô hiệu hóa)
INSERT INTO [User](Username, Password, RoleId, IsActive)
VALUES (N'inactiveuser', N'$2a$11$VnvGnm9.gm28mg2ediLgmut.gjBXi/whGoQQvz.rCnC0x6QMhr5VW', N'VT-04', 0);
GO

-- =========================================================
-- 3. DANH MỤC THUỐC
-- =========================================================
INSERT INTO dbo.Medicine (MedicineId, MedicineName, StockQuantity)
VALUES 
    ('MED001', N'Amlodipine 5mg', 600),
    ('MED002', N'Bisoprolol 5mg', 450),
    ('MED003', N'Rosuvastatin 10mg', 500),
    ('MED004', N'Citicoline 500mg', 300),
    ('MED005', N'Piracetam 800mg', 400),
    ('MED006', N'Gabapentin 300mg', 250),
    ('MED007', N'Omeprazole 20mg', 800),
    ('MED008', N'Silymarin 140mg (Bổ gan)', 650),
    ('MED009', N'Loperamide 2mg', 700),
    ('MED010', N'Salbutamol 2mg', 400),
    ('MED011', N'Budesonide (Khí dung)', 200),
    ('MED012', N'Acetylcysteine 200mg', 900),
    ('MED013', N'Metformin 850mg', 550),
    ('MED014', N'Gliclazide 30mg', 450),
    ('MED015', N'Levothyroxine 50mcg', 300),
    ('MED016', N'Meloxicam 7.5mg', 500),
    ('MED017', N'Glucosamine 1500mg', 600),
    ('MED018', N'Celecoxib 200mg', 400),
    ('MED019', N'Furosemide 40mg', 350),
    ('MED020', N'Tamsulosin 0.4mg', 280),
    ('MED021', N'Hapacol 250 (Gói hạ sốt)', 1500),
    ('MED022', N'Oresol vị cam', 2000),
    ('MED023', N'Sắt + Acid Folic', 800),
    ('MED024', N'Clotrimazole 100mg (Viên đặt)', 300),
    ('MED025', N'Ketoconazole 2% (Kem bôi)', 450),
    ('MED026', N'Acyclovir 5% (Trị Herpes)', 350),
    ('MED027', N'Fusidic acid 2%', 400),
    ('MED028', N'Xylometazoline 0.1% (Nhỏ mũi)', 850),
    ('MED029', N'Otrivin 0.05%', 600),
    ('MED030', N'Rodogyl (Spiramycin + Metronidazole)', 750),
    ('MED031', N'Tobramycin 0.3% (Nhỏ mắt)', 900),
    ('MED032', N'V.Rohto Vitamin', 1200),
    ('MED033', N'Sertraline 50mg', 200),
    ('MED034', N'Diazepam 5mg', 150),
    ('MED035', N'Amoxicillin + Clavulanate 1g', 600),
    ('MED036', N'Tenofovir 300mg', 250),
    ('MED037', N'Sildenafil 50mg', 150),
    ('MED038', N'Cetirizine 10mg', 700),
    ('MED039', N'Methylprednisolone 16mg', 550),
    ('MED040', N'Vitamin Tổng Hợp Centrum', 400);
GO

-- =========================================================
-- 4. KHUNG GIỜ LÀM VIỆC (TimeSlots)
-- =========================================================
INSERT INTO TimeSlot(TimeSlotId, DoctorId, StartTime, EndTime, MaxSlots, BookedSlots, Date)
VALUES
(N'TS-01', N'BS-1', '07:30:00', '09:30:00', 10, 0, '2026-08-24'),
(N'TS-02', N'BS-1', '09:30:00', '11:30:00', 10, 0, '2026-08-27'),
(N'TS-03', N'BS-1', '13:30:00', '15:30:00', 10, 0, '2026-08-30'),
(N'TS-04', N'BS-1', '15:30:00', '17:30:00', 10, 0, '2026-09-02'),
(N'TS-05', N'BS-1', '07:30:00', '09:30:00', 10, 0, '2026-09-05'),
(N'TS-06', N'BS-1', '09:30:00', '11:30:00', 10, 0, '2026-09-08'),
(N'TS-07', N'BS-1', '13:30:00', '15:30:00', 10, 0, '2026-09-11'),
(N'TS-08', N'BS-1', '15:30:00', '17:30:00', 10, 0, '2026-09-14'),
(N'TS-09', N'BS-1', '07:30:00', '09:30:00', 10, 0, '2026-09-17'),
(N'TS-10', N'BS-1', '09:30:00', '11:30:00', 10, 0, '2026-09-20'),
(N'TS-11', N'BS-1', '13:30:00', '15:30:00', 10, 0, '2026-09-23'),
(N'TS-12', N'BS-1', '15:30:00', '17:30:00', 10, 0, '2026-09-26'),
(N'TS-13', N'BS-1', '07:30:00', '09:30:00', 10, 0, '2026-09-29'),
(N'TS-14', N'BS-1', '09:30:00', '11:30:00', 10, 0, '2026-10-02'),
(N'TS-15', N'BS-1', '13:30:00', '15:30:00', 10, 0, '2026-10-05'),
(N'TS-16', N'BS-1', '15:30:00', '17:30:00', 10, 0, '2026-10-08'),
(N'TS-17', N'BS-2', '08:00:00', '10:00:00', 10, 0, '2026-09-15'),
(N'TS-18', N'BS-1', '10:00:00', '12:00:00',  0, 0, '2026-09-16'),
(N'TS-19', N'BS-2', '13:30:00', '15:30:00', 10, 0, '2026-09-16'),
(N'TS-20', N'BS-1', '08:00:00', '10:00:00', 10, 1, '2026-09-21'),
(N'TS-21', N'BS-2', '14:00:00', '16:00:00', 10, 1, '2026-09-21'),
(N'TS-22', N'BS-1', '08:00:00', '10:00:00', 10, 1, '2026-09-22'),
(N'TS-23', N'BS-2', '14:00:00', '16:00:00', 10, 1, '2026-09-24'),
(N'TS-24', N'BS-1', '08:00:00', '10:00:00', 10, 1, '2026-09-25'),
(N'TS-25', N'BS-1', '08:00:00', '10:00:00', 10, 1, '2026-09-28'),
(N'TS-26', N'BS-2', '14:00:00', '16:00:00', 10, 1, '2026-09-30'),
(N'TS-27', N'BS-1', '08:00:00', '10:00:00', 10, 1, '2026-10-01'),
(N'TS-28', N'BS-2', '14:00:00', '16:00:00', 10, 1, '2026-10-03'),
(N'TS-29', N'BS-1', '08:00:00', '10:00:00', 10, 1, '2026-10-04'),
(N'TS-30', N'BS-1', '08:00:00', '10:00:00', 10, 0, '2026-10-06'),
(N'TS-31', N'BS-2', '14:00:00', '16:00:00', 10, 0, '2026-10-06'),
-- Ngày 07/10/2026
(N'TS-32', N'BS-1', '08:00:00', '10:00:00', 10, 0, '2026-10-07'),
(N'TS-33', N'BS-2', '14:00:00', '16:00:00', 10, 0, '2026-10-07'),
-- Ngày 08/10/2026
(N'TS-34', N'BS-1', '08:00:00', '10:00:00', 10, 0, '2026-10-08'),
(N'TS-35', N'BS-2', '14:00:00', '16:00:00', 10, 0, '2026-10-08'),
-- Ngày 09/10/2026
(N'TS-36', N'BS-1', '08:00:00', '10:00:00', 10, 0, '2026-10-09'),
(N'TS-37', N'BS-2', '14:00:00', '16:00:00', 10, 0, '2026-10-09'),
-- Ngày 10/10/2026
(N'TS-38', N'BS-1', '08:00:00', '10:00:00', 10, 0, '2026-10-10'),
(N'TS-39', N'BS-2', '14:00:00', '16:00:00', 10, 0, '2026-10-10'),
-- Ngày 11/10/2026
(N'TS-40', N'BS-1', '08:00:00', '10:00:00', 10, 0, '2026-10-11'),
(N'TS-41', N'BS-2', '14:00:00', '16:00:00', 10, 0, '2026-10-11'),
-- Ngày 12/10/2026
(N'TS-42', N'BS-1', '08:00:00', '10:00:00', 10, 0, '2026-10-12'),
(N'TS-43', N'BS-2', '14:00:00', '16:00:00', 10, 0, '2026-10-12'),
-- Ngày 13/10/2026
(N'TS-44', N'BS-1', '08:00:00', '10:00:00', 10, 0, '2026-10-13'),
(N'TS-45', N'BS-2', '14:00:00', '16:00:00', 10, 0, '2026-10-13'),
-- Ngày 14/10/2026
(N'TS-46', N'BS-1', '08:00:00', '10:00:00', 10, 0, '2026-10-14'),
(N'TS-47', N'BS-2', '14:00:00', '16:00:00', 10, 0, '2026-10-14'),
-- Ngày 15/10/2026
(N'TS-48', N'BS-1', '08:00:00', '10:00:00', 10, 0, '2026-10-15'),
(N'TS-49', N'BS-2', '14:00:00', '16:00:00', 10, 0, '2026-10-15'),
-- Ngày 16/10/2026
(N'TS-50', N'BS-1', '08:00:00', '10:00:00', 10, 0, '2026-10-16'),
(N'TS-51', N'BS-2', '14:00:00', '16:00:00', 10, 0, '2026-10-16'),
-- Ngày 17/10/2026
(N'TS-52', N'BS-1', '08:00:00', '10:00:00', 10, 0, '2026-10-17'),
(N'TS-53', N'BS-2', '14:00:00', '16:00:00', 10, 0, '2026-10-17'),
-- Ngày 18/10/2026
(N'TS-54', N'BS-1', '08:00:00', '10:00:00', 10, 0, '2026-10-18'),
(N'TS-55', N'BS-2', '14:00:00', '16:00:00', 10, 0, '2026-10-18'),
-- Ngày 19/10/2026
(N'TS-56', N'BS-1', '08:00:00', '10:00:00', 10, 0, '2026-10-19'),
(N'TS-57', N'BS-2', '14:00:00', '16:00:00', 10, 0, '2026-10-19'),
-- Ngày 20/10/2026
(N'TS-58', N'BS-1', '08:00:00', '10:00:00', 10, 0, '2026-10-20'),
(N'TS-59', N'BS-2', '14:00:00', '16:00:00', 10, 0, '2026-10-20'),
-- Ngày 21/10/2026
(N'TS-60', N'BS-1', '08:00:00', '10:00:00', 10, 0, '2026-10-21'),
(N'TS-61', N'BS-2', '14:00:00', '16:00:00', 10, 0, '2026-10-21'),
-- Ngày 22/10/2026
(N'TS-62', N'BS-1', '08:00:00', '10:00:00', 10, 0, '2026-10-22'),
(N'TS-63', N'BS-2', '14:00:00', '16:00:00', 10, 0, '2026-10-22'),
-- Ngày 23/10/2026
(N'TS-64', N'BS-1', '08:00:00', '10:00:00', 10, 0, '2026-10-23'),
(N'TS-65', N'BS-2', '14:00:00', '16:00:00', 10, 0, '2026-10-23'),
-- Ngày 24/10/2026
(N'TS-66', N'BS-1', '08:00:00', '10:00:00', 10, 0, '2026-10-24'),
(N'TS-67', N'BS-2', '14:00:00', '16:00:00', 10, 0, '2026-10-24'),
-- Ngày 25/10/2026
(N'TS-68', N'BS-1', '08:00:00', '10:00:00', 10, 0, '2026-10-25'),
(N'TS-69', N'BS-2', '14:00:00', '16:00:00', 10, 0, '2026-10-25'),
-- Ngày 26/10/2026
(N'TS-70', N'BS-1', '08:00:00', '10:00:00', 10, 0, '2026-10-26'),
(N'TS-71', N'BS-2', '14:00:00', '16:00:00', 10, 0, '2026-10-26'),
-- Ngày 27/10/2026
(N'TS-72', N'BS-1', '08:00:00', '10:00:00', 10, 0, '2026-10-27'),
(N'TS-73', N'BS-2', '14:00:00', '16:00:00', 10, 0, '2026-10-27');
GO

-- =========================================================
-- 5. LỊCH HẸN (Appointments)
-- =========================================================
INSERT INTO dbo.Appointment (AppointmentId, TimeSlotId, PatientId, StatusId)
VALUES 
(N'LH-001', N'TS-01', N'BN-1', N'S-04'), 
(N'LH-002', N'TS-02', N'BN-1', N'S-01'), 
(N'LH-003', N'TS-03', N'BN-1', N'S-02'), 
(N'LH-004', N'TS-04', N'BN-1', N'S-03'), 
(N'LH-005', N'TS-05', N'BN-1', N'S-05'),
(N'LH-006', N'TS-06', N'BN-1', N'S-06'), 
(N'LH-007', N'TS-17', N'BN-2', N'S-02'), 
(N'LH-008', N'TS-07', N'BN-1', N'S-03'),
(N'LH-009', N'TS-19', N'BN-2', N'S-02'),
(N'LH-010', N'TS-20', N'BN-1', N'S-04'),
(N'LH-011', N'TS-21', N'BN-7', N'S-06'), 
(N'LH-012', N'TS-22', N'BN-2', N'S-04'),
(N'LH-013', N'TS-23', N'BN-1', N'S-06'),
(N'LH-014', N'TS-24', N'BN-7', N'S-04'),
(N'LH-015', N'TS-25', N'BN-1', N'S-04'),
(N'LH-016', N'TS-26', N'BN-2', N'S-06'),
(N'LH-017', N'TS-27', N'BN-2', N'S-04'),
(N'LH-018', N'TS-28', N'BN-7', N'S-06'),
(N'LH-019', N'TS-29', N'BN-7', N'S-06'),
(N'LH-020', N'TS-15', N'BN-1', N'S-04'); 
GO
INSERT INTO dbo.ExaminationForm (FormId, AppointmentId, Diagnosis, LabTestRequest, LabTestResult)
VALUES 
(N'PK-001', N'LH-001', N'Tăng huyết áp vô căn, mỡ máu cao', N'Đo điện tâm đồ (ECG), Xét nghiệm sinh hóa máu', N'Cholesterol cao, ECG bình thường'),
(N'PK-002', N'LH-007', N'Kiem tra bo sung', N'Xet nghiem mau', N'Binh thuong'),
(N'PK-003', N'LH-008', N'Kiem tra dinh ky', N'Xet nghiem mau', N'Binh thuong'),
(N'PK-010', N'LH-010', N'Đau dạ dày', N'Nội soi dạ dày', N'Viêm loét dạ dày nhẹ'),
(N'PK-012', N'LH-012', N'Suy nhược cơ thể', N'Xét nghiệm máu tổng quát', N'Thiếu máu nhẹ'),
(N'PK-014', N'LH-014', N'Viêm họng hạt', N'Không', N'Không'),
(N'PK-015', N'LH-015', N'Đau dạ dày (Tái khám)', N'Không', N'Đã giảm triệu chứng'),
(N'PK-017', N'LH-017', N'Suy nhược (Tái khám)', N'Kiểm tra lại công thức máu', N'Chỉ số sắt tăng lên bình thường'),
(N'PK-020', N'LH-020', N'Đau dạ dày (Tái khám đợt 2)', N'Nội soi dạ dày', N'Vết loét đã lành')
GO

INSERT INTO dbo.Prescription (PrescriptionId, FormId, PrescribedDate)
VALUES 
(N'DT-001', N'PK-001', GETDATE()),
(N'DT-010', N'PK-010', '2026-09-21'),
(N'DT-015', N'PK-015', '2026-09-28');

INSERT INTO dbo.PrescriptionDetail (PrescriptionId, MedicineId, Dosage, PrescribedQuantity)
VALUES 
(N'DT-001', N'MED001', N'Uống 1 viên vào buổi sáng sau khi ăn', 30),
(N'DT-001', N'MED003', N'Uống 1 viên vào buổi tối sau khi ăn', 30),
(N'DT-010', N'MED007', N'Uống 1 viên trước khi ăn sáng 30p', 14),
(N'DT-015', N'MED007', N'Uống 1 viên trước khi ăn sáng 30p (Uống duy trì)', 14);

UPDATE dbo.Medicine SET StockQuantity = StockQuantity - 30 WHERE MedicineId = N'MED001';
UPDATE dbo.Medicine SET StockQuantity = StockQuantity - 30 WHERE MedicineId = N'MED003';
UPDATE dbo.Medicine SET StockQuantity = StockQuantity - 28 WHERE MedicineId = N'MED007';
GO

INSERT INTO dbo.SystemLog (LogId, Id, Content, Timestamp)
VALUES 
(N'LOG-001', (SELECT Id FROM [User] WHERE Username = 'doctor'), N'Bác sĩ BS-1 đã hoàn tất khám cho bệnh nhân BN-1 (Mã lịch: LH-001)', GETDATE()),
(N'LOG-002', (SELECT Id FROM [User] WHERE Username = 'doctor'), N'Hệ thống ghi nhận đơn thuốc DT-001 được xuất cho phiếu khám PK-001', GETDATE()),
(N'LOG-003', (SELECT Id FROM [User] WHERE Username = 'doctor'), N'Bác sĩ BS-1 ghi nhận bệnh nhân BN-1 tái khám thành công (Mã lịch: LH-015)', '2026-09-28 10:15:00'),
(N'LOG-004', (SELECT Id FROM [User] WHERE Username = 'letan'), N'Lễ tân ghi nhận bệnh nhân BN-7 bỏ hẹn (Mã lịch: LH-011)', '2026-09-21 17:00:00');
GO