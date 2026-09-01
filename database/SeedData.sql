USE ClinicSystem
GO
INSERT INTO Role(RoleId,RoleName)
VALUES(N'VT-01',N'Quản trị'),
(N'VT-02',N'Bác sĩ'),
(N'VT-03',N'Lễ tân'),
(N'VT-04',N'Bệnh nhân')
GO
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
-- 1. Admin
INSERT INTO [User](Username, Password, RoleId,IsActive)
VALUES(N'admin', N'$2a$11$D8QPwm7JsIWcJ8WS5WzcPeBstJCIBKahNvzZm5Mx2D011FB8QX8ci',N'VT-01',1);
INSERT INTO Admin (AdminId, AdminName,Email, Id)
VALUES (N'AD-1', N'admin',N'admin@gmail.com', SCOPE_IDENTITY());
GO

-- 2. Doctor (Bác sĩ)
INSERT INTO [User](Username, Password, RoleId,IsActive)
VALUES(N'doctor', N'$2a$11$d6GPQ74N5i1lv1EaunEC7e8r6j6Zngo7dT.Zq7ZwgUxrToCZFLfh6',N'VT-02', 1);
INSERT INTO Doctor(DoctorId, DoctorName,Email, Id)
VALUES(N'BS-1', N'bacsi',N'bacsi@gmail.com', SCOPE_IDENTITY());
GO

-- 3. Receptionist (Lễ tân)
INSERT INTO [User](Username, Password, RoleId,IsActive)
VALUES(N'letan', N'$2a$11$nq7IVWiNp8gcqa31VOgmIOaN8UL7SZ3BoIDHP.fmwYJoSXckh1Gcy',N'VT-03', 1);
INSERT INTO Receptionist(ReceptionistId, ReceptionistName,Email, Id)
VALUES (N'LT-1', N'letan',N'letan@gmail.com',SCOPE_IDENTITY());
GO

-- 4. Patient (Bệnh nhân)
INSERT INTO [User](Username, Password, RoleId,IsActive) 
VALUES(N'nguyenvana', N'$2a$11$VnvGnm9.gm28mg2ediLgmut.gjBXi/whGoQQvz.rCnC0x6QMhr5VW',N'VT-04',1);
INSERT INTO Patient(PatientId, FullName, Email, PhoneNumber, MedicalHistory, Gender, Address, DateOfBirth, Allergies, Id)
VALUES(N'BN-1', N'Nguyen Van A', N'nguyenvana@gmail.com', N'0901111111', N'Khoe manh', N'Nam', N'TP. Hồ Chí Minh', '2000-01-01', N'Khong', SCOPE_IDENTITY());


INSERT INTO PatientRecord(RecordId, PatientId, CreatedDate, IsActive)
VALUES
(N'HSBN-1', N'BN-1', GETDATE(), 1)
GO

INSERT INTO Status (StatusId, StatusName) VALUES 
('S-01', N'Chờ xác nhận'),
('S-02', N'Đã xác nhận'),
('S-03', N'Đã khám'),
('S-04', N'Hoàn tất'),
('S-05', N'Đã hủy'),
('S-06', N'Bỏ hẹn'),
('S-07',N'Hàng chờ')
GO

INSERT INTO dbo.Medicine (MedicineId, MedicineName, StockQuantity)
VALUES 
    -- CK-01: Tim mạch (Thuốc huyết áp, mỡ máu, tim)
    ('MED001', N'Amlodipine 5mg', 600),
    ('MED002', N'Bisoprolol 5mg', 450),
    ('MED003', N'Rosuvastatin 10mg', 500),

    -- CK-02: Thần kinh (Thuốc bổ não, động kinh)
    ('MED004', N'Citicoline 500mg', 300),
    ('MED005', N'Piracetam 800mg', 400),
    ('MED006', N'Gabapentin 300mg', 250),

    -- CK-03: Tiêu hóa - Gan mật (Thuốc dạ dày, giải độc gan)
    ('MED007', N'Omeprazole 20mg', 800),
    ('MED008', N'Silymarin 140mg (Bổ gan)', 650),
    ('MED009', N'Loperamide 2mg', 700),

    -- CK-04: Hô hấp (Thuốc ho, hen suyễn)
    ('MED010', N'Salbutamol 2mg', 400),
    ('MED011', N'Budesonide (Khí dung)', 200),
    ('MED012', N'Acetylcysteine 200mg', 900),

    -- CK-05: Nội tiết (Thuốc tiểu đường, tuyến giáp)
    ('MED013', N'Metformin 850mg', 550),
    ('MED014', N'Gliclazide 30mg', 450),
    ('MED015', N'Levothyroxine 50mcg', 300),

    -- CK-06: Cơ xương khớp (Thuốc giảm đau, kháng viêm, sụn)
    ('MED016', N'Meloxicam 7.5mg', 500),
    ('MED017', N'Glucosamine 1500mg', 600),
    ('MED018', N'Celecoxib 200mg', 400),

    -- CK-07: Thận - Tiết niệu (Thuốc lợi tiểu, phì đại tuyến tiền liệt)
    ('MED019', N'Furosemide 40mg', 350),
    ('MED020', N'Tamsulosin 0.4mg', 280),

    -- CK-08: Nhi khoa (Thuốc hạ sốt, bù nước cho trẻ em)
    ('MED021', N'Hapacol 250 (Gói hạ sốt)', 1500),
    ('MED022', N'Oresol vị cam', 2000),

    -- CK-09: Sản phụ khoa (Vitamin bà bầu, thuốc đặt)
    ('MED023', N'Sắt + Acid Folic', 800),
    ('MED024', N'Clotrimazole 100mg (Viên đặt)', 300),

    -- CK-10: Da liễu (Thuốc bôi ngoài da, trị mụn, nấm)
    ('MED025', N'Ketoconazole 2% (Kem bôi)', 450),
    ('MED026', N'Acyclovir 5% (Trị Herpes)', 350),
    ('MED027', N'Fusidic acid 2%', 400),

    -- CK-11: Tai Mũi Họng (Thuốc nhỏ mũi, kháng viêm)
    ('MED028', N'Xylometazoline 0.1% (Nhỏ mũi)', 850),
    ('MED029', N'Otrivin 0.05%', 600),

    -- CK-12: Răng Hàm Mặt (Kháng sinh nha khoa)
    ('MED030', N'Rodogyl (Spiramycin + Metronidazole)', 750),

    -- CK-13: Mắt (Thuốc nhỏ mắt)
    ('MED031', N'Tobramycin 0.3% (Nhỏ mắt)', 900),
    ('MED032', N'V.Rohto Vitamin', 1200),

    -- CK-15: Tâm thần (Thuốc an thần, trầm cảm)
    ('MED033', N'Sertraline 50mg', 200),
    ('MED034', N'Diazepam 5mg', 150),

    -- CK-16: Truyền nhiễm (Kháng sinh mạnh, kháng virus)
    ('MED035', N'Amoxicillin + Clavulanate 1g', 600),
    ('MED036', N'Tenofovir 300mg', 250),

    -- CK-26: Nam khoa
    ('MED037', N'Sildenafil 50mg', 150),

    -- CK-27: Dị ứng - Miễn dịch lâm sàng
    ('MED038', N'Cetirizine 10mg', 700),
    ('MED039', N'Methylprednisolone 16mg', 550),

    -- CK-28: Dinh dưỡng
    ('MED040', N'Vitamin Tổng Hợp Centrum', 400);
GO

UPDATE Doctor
SET SpecialtyId = N'CK-01'
WHERE DoctorId = N'BS-1'

GO

INSERT INTO TimeSlot(TimeSlotId, DoctorId, StartTime, EndTime, MaxSlots, BookedSlots, Date)
VALUES
-- Tuần 24/08
(N'TS-01', N'BS-1', '07:30:00', '09:30:00', 10, 0, '2026-08-24'), -- Ngày 24/08
(N'TS-02', N'BS-1', '09:30:00', '11:30:00', 10, 0, '2026-08-27'), -- Ngày 27/08
(N'TS-03', N'BS-1', '13:30:00', '15:30:00', 10, 0, '2026-08-30'), -- Ngày 30/08

-- Tuần 31/08
(N'TS-04', N'BS-1', '15:30:00', '17:30:00', 10, 0, '2026-09-02'), -- Ngày 02/09
(N'TS-05', N'BS-1', '07:30:00', '09:30:00', 10, 0, '2026-09-05'), -- Ngày 05/09

-- Các tuần tiếp theo trong tháng 9
(N'TS-06', N'BS-1', '09:30:00', '11:30:00', 10, 0, '2026-09-08'), -- Ngày 08/09
(N'TS-07', N'BS-1', '13:30:00', '15:30:00', 10, 0, '2026-09-11'), -- Ngày 11/09
(N'TS-08', N'BS-1', '15:30:00', '17:30:00', 10, 0, '2026-09-14'), -- Ngày 14/09
(N'TS-09', N'BS-1', '07:30:00', '09:30:00', 10, 0, '2026-09-17'), -- Ngày 17/09
(N'TS-10', N'BS-1', '09:30:00', '11:30:00', 10, 0, '2026-09-20'), -- Ngày 20/09
(N'TS-11', N'BS-1', '13:30:00', '15:30:00', 10, 0, '2026-09-23'), -- Ngày 23/09
(N'TS-12', N'BS-1', '15:30:00', '17:30:00', 10, 0, '2026-09-26'), -- Ngày 26/09
(N'TS-13', N'BS-1', '07:30:00', '09:30:00', 10, 0, '2026-09-29'), -- Ngày 29/09

-- Sang đầu tháng 10
(N'TS-14', N'BS-1', '09:30:00', '11:30:00', 10, 0, '2026-10-02'), -- Ngày 02/10
(N'TS-15', N'BS-1', '13:30:00', '15:30:00', 10, 0, '2026-10-05'), -- Ngày 05/10
(N'TS-16', N'BS-1', '15:30:00', '17:30:00', 10, 0, '2026-10-08'); -- Ngày 08/10
GO
GO
-- 1. Thêm lịch hẹn (Appointment)
-- Bệnh nhân BN-1 khám ca TS-01 (Đã hoàn tất khám - Trạng thái S-04)
INSERT INTO dbo.Appointment (AppointmentId, TimeSlotId, PatientId, StatusId)
VALUES 
(N'LH-001', N'TS-01', N'BN-1', N'S-04'), -- S-04: Hoàn tất (Đã khám xong và có đơn thuốc, khớp với Data bên dưới)
(N'LH-002', N'TS-02', N'BN-1', N'S-01'), -- S-01: Chờ xác nhận (Bệnh nhân mới đặt, lễ tân chưa duyệt)
(N'LH-003', N'TS-03', N'BN-1', N'S-02'), -- S-02: Đã xác nhận (Lễ tân đã duyệt, chờ đến giờ khám)
(N'LH-004', N'TS-04', N'BN-1', N'S-03'), -- S-03: Đã khám (Bác sĩ khám xong nhưng chưa hoàn tất thủ tục/thanh toán)
(N'LH-005', N'TS-05', N'BN-1', N'S-05'), -- S-05: Đã hủy (Bệnh nhân hoặc phòng khám hủy hẹn)
(N'LH-006', N'TS-06', N'BN-1', N'S-06'); -- S-06: Bỏ hẹn (Bệnh nhân không đến khám)
GO

-- 2. Thêm phiếu khám bệnh (ExaminationForm)
-- Bác sĩ tim mạch ghi nhận chẩn đoán cho lịch hẹn APT-01
INSERT INTO dbo.ExaminationForm (FormId, AppointmentId, Diagnosis, LabTestRequest, LabTestResult)
VALUES 
(N'PK-001', N'LH-001', N'Tăng huyết áp vô căn, mỡ máu cao', N'Đo điện tâm đồ (ECG), Xét nghiệm sinh hóa máu', N'Cholesterol cao, ECG bình thường');
GO

-- 3. Thêm đơn thuốc (Prescription)
-- Cấp đơn thuốc cho phiếu khám EXM-01
INSERT INTO dbo.Prescription (PrescriptionId, FormId, PrescribedDate)
VALUES 
(N'DT-001', N'PK-001', GETDATE());
GO

-- 4. Thêm chi tiết đơn thuốc (PrescriptionDetail)
-- Kê thuốc Tim mạch (MED001, MED003) lấy từ danh mục của bạn
INSERT INTO dbo.PrescriptionDetail (PrescriptionId, MedicineId, Dosage, PrescribedQuantity)
VALUES 
(N'DT-001', N'MED001', N'Uống 1 viên vào buổi sáng sau khi ăn', 30),
(N'DT-001', N'MED003', N'Uống 1 viên vào buổi tối sau khi ăn', 30);
GO

-- 5. Cập nhật lại tồn kho thuốc (Trừ đi số lượng đã kê)
UPDATE dbo.Medicine SET StockQuantity = StockQuantity - 30 WHERE MedicineId = N'MED001';
UPDATE dbo.Medicine SET StockQuantity = StockQuantity - 30 WHERE MedicineId = N'MED003';
GO

-- 6. Thêm nhật ký hệ thống (SystemLog)
-- Ghi nhận thao tác của Bác sĩ (Id = 2)
INSERT INTO dbo.SystemLog (LogId, Id, Content, Timestamp)
VALUES 
(N'LOG-001', 2, N'Bác sĩ BS-1 đã hoàn tất khám cho bệnh nhân BN-1 (Mã lịch: LH-001)', GETDATE()),
(N'LOG-002', 2, N'Hệ thống ghi nhận đơn thuốc DT-001 được xuất cho phiếu khám PK-001', GETDATE());
GO

-- Du lieu bo sung cho cac HTTP defect test
IF NOT EXISTS (SELECT 1 FROM [User] WHERE Username = N'inactiveuser')
BEGIN
    INSERT INTO [User](Username, Password, RoleId, IsActive)
    VALUES(N'inactiveuser', N'$2a$11$VnvGnm9.gm28mg2ediLgmut.gjBXi/whGoQQvz.rCnC0x6QMhr5VW', N'VT-04', 0);
END

IF NOT EXISTS (SELECT 1 FROM [User] WHERE Username = N'patienttwo')
BEGIN
    INSERT INTO [User](Username, Password, RoleId, IsActive)
    VALUES(N'patienttwo', N'$2a$11$VnvGnm9.gm28mg2ediLgmut.gjBXi/whGoQQvz.rCnC0x6QMhr5VW', N'VT-04', 1);

    DECLARE @PatientTwoUserId INT = SCOPE_IDENTITY();
    INSERT INTO Patient(PatientId, Id, FullName, Email, PhoneNumber, MedicalHistory, Gender, Address, DateOfBirth, Allergies)
    VALUES(N'BN-2', @PatientTwoUserId, N'Nguyen Van B', N'patienttwo@gmail.com', N'0902222222', N'Khong co', N'Nam', N'Da Nang', '1998-05-10', N'Khong');
    INSERT INTO PatientRecord(RecordId, PatientId, CreatedDate, IsActive)
    VALUES(N'HSBN-2', N'BN-2', GETDATE(), 1);
END

IF NOT EXISTS (SELECT 1 FROM [User] WHERE Username = N'doctor2')
BEGIN
    INSERT INTO [User](Username, Password, RoleId, IsActive)
    VALUES(N'doctor2', N'$2a$11$d6GPQ74N5i1lv1EaunEC7e8r6j6Zngo7dT.Zq7ZwgUxrToCZFLfh6', N'VT-02', 1);

    DECLARE @DoctorTwoUserId INT = SCOPE_IDENTITY();
    INSERT INTO Doctor(DoctorId, DoctorName, Email, Id, SpecialtyId, DayOff)
    VALUES(N'BS-2', N'bacsi2', N'bacsi2@gmail.com', @DoctorTwoUserId, N'CK-01', N'');
END

IF NOT EXISTS (SELECT 1 FROM TimeSlot WHERE TimeSlotId = N'TS-17')
BEGIN
    INSERT INTO TimeSlot(TimeSlotId, DoctorId, StartTime, EndTime, MaxSlots, BookedSlots, Date)
    VALUES
    (N'TS-17', N'BS-2', '08:00:00', '10:00:00', 10, 0, '2026-09-15'),
    (N'TS-18', N'BS-1', '10:00:00', '12:00:00', 0, 0, '2026-09-16');
END

IF NOT EXISTS (SELECT 1 FROM Appointment WHERE AppointmentId = N'APT-07')
BEGIN
    INSERT INTO Appointment(AppointmentId, TimeSlotId, PatientId, StatusId)
    VALUES(N'APT-07', N'TS-17', N'BN-2', N'S-02');
END

IF NOT EXISTS (SELECT 1 FROM ExaminationForm WHERE FormId = N'EXM-02')
BEGIN
    INSERT INTO ExaminationForm(FormId, AppointmentId, Diagnosis, LabTestRequest, LabTestResult)
    VALUES(N'PK-002', N'LH-007', N'Kiem tra bo sung', N'Xet nghiem mau', N'Binh thuong');
END

IF NOT EXISTS (SELECT 1 FROM Appointment WHERE AppointmentId = N'APT-08')
BEGIN
    INSERT INTO Appointment(AppointmentId, TimeSlotId, PatientId, StatusId)
    VALUES(N'LH-008', N'TS-07', N'BN-1', N'S-03');
END

IF NOT EXISTS (SELECT 1 FROM ExaminationForm WHERE FormId = N'EXM-03')
BEGIN
    INSERT INTO ExaminationForm(FormId, AppointmentId, Diagnosis, LabTestRequest, LabTestResult)
    VALUES(N'PK-003', N'LH-008', N'Kiem tra dinh ky', N'Xet nghiem mau', N'Binh thuong');
END
GO