-- ============================================================
-- INTEGRATION TESTS BR-05: Xu ly nhac hen va huy lich tu dong
-- BR-05: Thoi diem va so lan nhac hen do phong kham cau hinh
-- Mo ta: Kiem thu tich hop cac stored procedure:
--   1. sp_ProcessUnsentConfirmations  (worker.js, setInterval 60s)
--   2. sp_ProcessRemindersAndNoShows  (worker.js, setInterval 1800s)
-- Cach chay: sqlcmd -S . -E -d ClinicSystem -i docs/kiem-thu/br05-integration-tests-sql.sql
-- ============================================================
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;

USE ClinicSystem;
GO

PRINT '======================================================'
PRINT 'BR-05 INTEGRATION TESTS - Bat dau'
PRINT 'Thoi diem chay: ' + CONVERT(VARCHAR, GETDATE(), 120)
PRINT '======================================================'
PRINT ''
GO

-- ============================================================
-- SETUP: Don du lieu kiem thu cu (neu co)
-- ============================================================
DELETE FROM Appointment WHERE AppointmentId LIKE 'TEST-%';
DELETE FROM TimeSlot    WHERE TimeSlotId    LIKE 'TEST-%';
DELETE FROM Patient     WHERE PhoneNumber   = '0900000099';
DELETE FROM [User]      WHERE Username      = 'testworker99';
GO

DECLARE @DoctorId   NVARCHAR(10) = (SELECT TOP 1 DoctorId FROM Doctor);
DECLARE @Now        DATETIME     = GETDATE();

-- Tao benh nhan test dung chung
INSERT INTO [User] (Username, [Password], RoleId, isActive)
VALUES ('testworker99', 'dummyhash', 'VT-04', 1);

DECLARE @TestUserId INT = (SELECT TOP 1 Id FROM [User] WHERE Username = 'testworker99');

DECLARE @TestPatientId NVARCHAR(10) = 'PT-TEST01';
INSERT INTO Patient (PatientId, Id, FullName, PhoneNumber, Email, Gender, DateOfBirth, Address)
VALUES (@TestPatientId, @TestUserId, N'Benh Nhan Test BR-05', '0900000099', 'testbr05@clinic.com', N'Nam', '1990-01-01', N'Test Address');

PRINT 'SETUP: Tao du lieu kiem thu hoan tat.'
PRINT '  DoctorId    : ' + ISNULL(@DoctorId, 'NULL')
PRINT '  PatientId   : ' + ISNULL(@TestPatientId, 'NULL')
PRINT ''

-- ============================================================
-- TC-BR05-SQL-001
-- Ten TC   : sp_ProcessUnsentConfirmations - Gui mail xac nhan lich S-02 chua gui
-- Tien DK  : Co lich hen S-02 voi IsConfirmEmailSent = 0
-- Expected : IsConfirmEmailSent = 1 sau khi procedure chay
-- ============================================================
PRINT '--- TC-BR05-SQL-001: sp_ProcessUnsentConfirmations (lich S-02 chua gui mail) ---'

INSERT INTO TimeSlot (TimeSlotId, DoctorId, [Date], StartTime, EndTime, MaxSlots, BookedSlots)
VALUES ('TEST-TS01', @DoctorId, CAST(DATEADD(day,1,@Now) AS DATE), '08:00', '08:30', 5, 0);

INSERT INTO Appointment (AppointmentId, PatientId, TimeSlotId, StatusId, IsConfirmEmailSent, IsReminded)
VALUES ('TEST-A001', @TestPatientId, 'TEST-TS01', 'S-02', 0, 0);

EXEC sp_ProcessUnsentConfirmations;

DECLARE @ConfirmSent001 BIT = (SELECT IsConfirmEmailSent FROM Appointment WHERE AppointmentId = 'TEST-A001');

IF @ConfirmSent001 = 1
    PRINT '  [PASS] TC-BR05-SQL-001: IsConfirmEmailSent da duoc cap nhat thanh 1 sau khi procedure chay.'
ELSE
    PRINT '  [FAIL] TC-BR05-SQL-001: IsConfirmEmailSent van = 0 - procedure khong cap nhat duoc.'
PRINT ''

-- ============================================================
-- TC-BR05-SQL-002
-- Ten TC   : sp_ProcessUnsentConfirmations - Lich da gui khong gui lai
-- Tien DK  : Co lich hen S-02 voi IsConfirmEmailSent = 1
-- Expected : Procedure khong tra hang do trong recordset; IsConfirmEmailSent van = 1
-- ============================================================
PRINT '--- TC-BR05-SQL-002: sp_ProcessUnsentConfirmations (lich da gui khong gui lai) ---'

INSERT INTO TimeSlot (TimeSlotId, DoctorId, [Date], StartTime, EndTime, MaxSlots, BookedSlots)
VALUES ('TEST-TS02', @DoctorId, CAST(DATEADD(day,2,@Now) AS DATE), '09:00', '09:30', 5, 0);

INSERT INTO Appointment (AppointmentId, PatientId, TimeSlotId, StatusId, IsConfirmEmailSent, IsReminded)
VALUES ('TEST-A002', @TestPatientId, 'TEST-TS02', 'S-02', 1, 0);

EXEC sp_ProcessUnsentConfirmations;

DECLARE @StillSent002 BIT = (SELECT IsConfirmEmailSent FROM Appointment WHERE AppointmentId = 'TEST-A002');

IF @StillSent002 = 1
    PRINT '  [PASS] TC-BR05-SQL-002: Lich da gui (TEST-A002) khong bi gui lai (IsConfirmEmailSent van = 1).'
ELSE
    PRINT '  [FAIL] TC-BR05-SQL-002: Procedure da xu ly sai - lich da gui bi reset.'
PRINT ''

-- ============================================================
-- TC-BR05-SQL-003
-- Ten TC   : sp_ProcessRemindersAndNoShows - Huy lich giu tam qua han (S-01 -> S-05)
-- Tien DK  : Lich hen S-01 co TimeSlot StartTime + 4h < NOW (qua HoldExpiration)
-- Expected : StatusId = 'S-05' sau khi procedure chay
-- ============================================================
PRINT '--- TC-BR05-SQL-003: sp_ProcessRemindersAndNoShows (huy giu tam qua han S-01 -> S-05) ---'

INSERT INTO TimeSlot (TimeSlotId, DoctorId, [Date], StartTime, EndTime, MaxSlots, BookedSlots)
VALUES ('TEST-TS03', @DoctorId, CAST(DATEADD(day,-1,@Now) AS DATE), '08:00', '08:30', 5, 1);

INSERT INTO Appointment (AppointmentId, PatientId, TimeSlotId, StatusId, IsConfirmEmailSent, IsReminded)
VALUES ('TEST-A003', @TestPatientId, 'TEST-TS03', 'S-01', 0, 0);

EXEC sp_ProcessRemindersAndNoShows;

DECLARE @NewStatus003 NVARCHAR(10) = (SELECT StatusId FROM Appointment WHERE AppointmentId = 'TEST-A003');

IF @NewStatus003 = 'S-05'
    PRINT '  [PASS] TC-BR05-SQL-003: Lich giu tam qua han da chuyen sang S-05 (Het han).'
ELSE
    PRINT '  [FAIL] TC-BR05-SQL-003: StatusId = ' + ISNULL(@NewStatus003,'NULL') + ' (expected S-05).'
PRINT ''

-- ============================================================
-- TC-BR05-SQL-004
-- Ten TC   : sp_ProcessRemindersAndNoShows - Danh dau No-show (S-02 -> S-06)
-- Tien DK  : Lich hen S-02 co TimeSlot EndTime da qua (benh nhan khong den)
-- Expected : StatusId = 'S-06' sau khi procedure chay
-- ============================================================
PRINT '--- TC-BR05-SQL-004: sp_ProcessRemindersAndNoShows (danh dau No-show S-02 -> S-06) ---'

INSERT INTO TimeSlot (TimeSlotId, DoctorId, [Date], StartTime, EndTime, MaxSlots, BookedSlots)
VALUES ('TEST-TS04', @DoctorId, CAST(DATEADD(day,-1,@Now) AS DATE), '10:00', '10:30', 5, 1);

INSERT INTO Appointment (AppointmentId, PatientId, TimeSlotId, StatusId, IsConfirmEmailSent, IsReminded)
VALUES ('TEST-A004', @TestPatientId, 'TEST-TS04', 'S-02', 1, 0);

EXEC sp_ProcessRemindersAndNoShows;

DECLARE @NewStatus004 NVARCHAR(10) = (SELECT StatusId FROM Appointment WHERE AppointmentId = 'TEST-A004');

IF @NewStatus004 = 'S-06'
    PRINT '  [PASS] TC-BR05-SQL-004: Lich khong den (No-show) da chuyen sang S-06.'
ELSE
    PRINT '  [FAIL] TC-BR05-SQL-004: StatusId = ' + ISNULL(@NewStatus004,'NULL') + ' (expected S-06).'
PRINT ''

-- ============================================================
-- TC-BR05-SQL-005
-- Ten TC   : sp_ProcessRemindersAndNoShows - Dat IsReminded = 1 cho lich trong 24h toi
-- Tien DK  : Lich hen S-02 voi IsReminded = 0, StartTime trong vong 24h ke tu hien tai
-- Expected : IsReminded = 1 sau khi procedure chay
-- ============================================================
PRINT '--- TC-BR05-SQL-005: sp_ProcessRemindersAndNoShows (IsReminded = 1 cho lich trong 24h) ---'

DECLARE @FutureDate005 DATE = CAST(DATEADD(hour, 12, @Now) AS DATE);
DECLARE @FutureTime005 TIME = CONVERT(TIME, DATEADD(hour, 12, @Now));
DECLARE @FutureEnd005  TIME = CONVERT(TIME, DATEADD(hour, 12, DATEADD(minute, 30, @Now)));

INSERT INTO TimeSlot (TimeSlotId, DoctorId, [Date], StartTime, EndTime, MaxSlots, BookedSlots)
VALUES ('TEST-TS05', @DoctorId, @FutureDate005, @FutureTime005, @FutureEnd005, 5, 1);

INSERT INTO Appointment (AppointmentId, PatientId, TimeSlotId, StatusId, IsConfirmEmailSent, IsReminded)
VALUES ('TEST-A005', @TestPatientId, 'TEST-TS05', 'S-02', 1, 0);

EXEC sp_ProcessRemindersAndNoShows;

DECLARE @IsReminded005 BIT = (SELECT IsReminded FROM Appointment WHERE AppointmentId = 'TEST-A005');

IF @IsReminded005 = 1
    PRINT '  [PASS] TC-BR05-SQL-005: IsReminded da duoc cap nhat thanh 1 (lich trong 24h toi).'
ELSE
    PRINT '  [FAIL] TC-BR05-SQL-005: IsReminded van = 0 - nhac hen khong hoat dong.'
PRINT ''

-- ============================================================
-- TC-BR05-SQL-006
-- Ten TC   : sp_ProcessRemindersAndNoShows - Khong nhac lai lich da nhac
-- Tien DK  : Lich hen S-02 voi IsReminded = 1 (da nhac roi), StartTime trong 24h toi
-- Expected : IsReminded = 1 (khong thay doi), StatusId = 'S-02'
-- ============================================================
PRINT '--- TC-BR05-SQL-006: sp_ProcessRemindersAndNoShows (khong nhac lai lich da nhac) ---'

DECLARE @FutureDate006 DATE = CAST(DATEADD(hour, 10, @Now) AS DATE);
DECLARE @FutureTime006 TIME = CONVERT(TIME, DATEADD(hour, 10, @Now));
DECLARE @FutureEnd006  TIME = CONVERT(TIME, DATEADD(hour, 10, DATEADD(minute, 30, @Now)));

INSERT INTO TimeSlot (TimeSlotId, DoctorId, [Date], StartTime, EndTime, MaxSlots, BookedSlots)
VALUES ('TEST-TS06', @DoctorId, @FutureDate006, @FutureTime006, @FutureEnd006, 5, 1);

INSERT INTO Appointment (AppointmentId, PatientId, TimeSlotId, StatusId, IsConfirmEmailSent, IsReminded)
VALUES ('TEST-A006', @TestPatientId, 'TEST-TS06', 'S-02', 1, 1);

EXEC sp_ProcessRemindersAndNoShows;

DECLARE @StillReminded006  BIT         = (SELECT IsReminded FROM Appointment WHERE AppointmentId = 'TEST-A006');
DECLARE @StatusStill006    NVARCHAR(10) = (SELECT StatusId   FROM Appointment WHERE AppointmentId = 'TEST-A006');

IF @StillReminded006 = 1 AND @StatusStill006 = 'S-02'
    PRINT '  [PASS] TC-BR05-SQL-006: Lich da nhac khong bi xu ly lai (IsReminded=1, Status=S-02).'
ELSE
    PRINT '  [FAIL] TC-BR05-SQL-006: Trang thai bi thay doi sai (IsReminded=' + CAST(@StillReminded006 AS VARCHAR) + ', Status=' + ISNULL(@StatusStill006,'NULL') + ').'
PRINT ''

-- ============================================================
-- TEARDOWN: Don du lieu test
-- ============================================================
DELETE FROM Appointment WHERE AppointmentId LIKE 'TEST-%';
DELETE FROM TimeSlot    WHERE TimeSlotId    LIKE 'TEST-%';
DELETE FROM Patient     WHERE PhoneNumber   = '0900000099';
DELETE FROM [User]      WHERE Username      = 'testworker99';

PRINT '======================================================'
PRINT 'BR-05 INTEGRATION TESTS - Hoan tat'
PRINT 'Teardown: Da xoa toan bo du lieu kiem thu.'
PRINT '======================================================'
GO
