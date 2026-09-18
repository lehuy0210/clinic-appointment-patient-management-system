SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

USE ClinicSystem
GO

/*
    TRACEABILITY - FUNCTIONAL REQUIREMENTS (FR)
    FR-01 Dang nhap: sp_Login
    FR-02 Dang ky: sp_Register
    FR-03 Cap nhat mat khau: sp_updatePassword
    FR-04 Xoa tai khoan: sp_deleteAccount
    FR-05 Khai bao chuyen khoa: sp_registerSpecialty, sp_GetSpecialtyList, sp_GetDoctorsBySpecialtyId
    FR-06 Quan ly lich lam viec: sp_registerSchedule, sp_GetDoctorMonthlySchedule, sp_GetAvailableSlotsByDoctor
    FR-07 Cap nhat thong tin ho so: sp_savePatientInfo
    FR-08 Xoa ho so kham: sp_deletePatientRecord
    FR-09 Xem ho so kham: sp_GetPatientRecord, sp_GetExaminationForm, sp_GetExaminationDetailsByAppointmentId
    FR-10 Dat lich kham: sp_BookingAppointment
    FR-11 Xem lich kham: sp_GetPatientAppointment, sp_GetAllPatientAppointments, sp_GetAllAppointments
    FR-12 Huy lich kham: sp_CancelAppointment
    FR-13 Cap nhat lich kham: sp_UpdateAppointment
    FR-14 Xac nhan lich hen: sp_ConfirmAppointment
    FR-15 Ghi phieu kham: sp_CreateExaminationForm
    FR-16 Ke don thuoc: sp_CreatePrescription
    FR-17 Xem phieu kham: sp_GetExaminationForm, sp_GetAllExaminationForms

    TRACEABILITY - BUSINESS RULES (BR)
    BR-01 Moi lich hen gan voi benh nhan, bac si va khung gio: sp_BookingAppointment
    BR-02 Khong trung lich khi dat dong thoi: sp_BookingAppointment, sp_registerSchedule
    BR-03 Gioi han luot kham va hang doi khi day: sp_BookingAppointment
    BR-04 Xac nhan khi con cho; giu cho tam het han: sp_ConfirmAppointment
        (co che giu cho tam can job/logic bo sung)
    BR-05 Nhac hen theo cau hinh (email/Zalo): chua co procedure trong file nay
    BR-06 Chi doi tuong co quyen moi duoc sua/huy lich: sp_UpdateAppointment,
        sp_CancelAppointment, sp_ConfirmAppointment
    BR-07 Ghi nhat ky thay doi lich hen, phieu kham, don thuoc: SystemLog
    BR-08 Bao mat du lieu benh nhan theo vai tro: sp_GetPatientAppointment,
        sp_GetExaminationForm, sp_GetAllExaminationForms, sp_CreatePrescription
    BR-09 Uu tien theo muc khan cap/thu tu va can bang tai: chua co procedure trong file nay
*/

-- FR-02 | Dang ky tai khoan
CREATE PROC sp_Register
(
	@Username nvarchar(100),
	@Password nvarchar(100),
	@RoleId nvarchar(10),
	@isActive bit 
)
AS
BEGIN
IF EXISTS (SELECT * FROM [User] WHERE Username = @Username)
	BEGIN
		THROW 51003, N'User_Already_Exists', 1;
		RETURN;
	END

	INSERT INTO [User](Username,Password,RoleId,isActive)
	VALUES(@Username,@Password,@RoleId,@isActive)
END
GO

-- FR-01 | Dang nhap
CREATE PROC sp_Login
(
	@AccountIdentifier nvarchar(100)
)
AS
BEGIN
    IF NOT EXISTS (
		SELECT 1 
		FROM [User] u
		LEFT JOIN Patient p ON u.Id = p.Id
		WHERE (u.Username = @AccountIdentifier OR p.PhoneNumber = @AccountIdentifier)
		  AND u.isActive = 1
	)

    BEGIN
		THROW 51004, N'Tài khoản không tồn tại', 1;
	END

SELECT 
		u.Id, 
		u.Username, 
		u.Password, 
		u.RoleId, 
		u.isActive
	FROM [User] u
	LEFT JOIN Patient p ON u.Id = p.Id
	WHERE 
		(u.Username = @AccountIdentifier OR p.PhoneNumber = @AccountIdentifier)
		AND u.isActive = 1
END
GO

-- FR-07 | Cap nhat thong tin ho so benh nhan
CREATE PROC sp_savePatientInfo
(
	@Id int,
	@FullName nvarchar(50),
	@PhoneNumber nvarchar(15),
	@MedicalHistory nvarchar(100),
	@Gender nvarchar(5),
	@Address nvarchar(100),
	@DateOfBirth date,
	@Allergies nvarchar(100),
	@Email nvarchar(100)
)
AS
BEGIN
    IF NOT EXISTS (SELECT 1 FROM [User] WHERE Id = @Id)
	BEGIN
		THROW 50000, N'BAD_REQUEST: Id tài khoản không tồn tại.', 1;
		RETURN;
	END

    IF EXISTS (SELECT 1 FROM Patient WHERE Email = @Email AND Id <> @Id)
    BEGIN
        THROW 52601, N'Email này đã được sử dụng bởi bệnh nhân khác. Vui lòng nhập email khác.', 1;
        RETURN;
    END

    IF EXISTS (SELECT 1 FROM Patient WHERE PhoneNumber = @PhoneNumber AND Id <> @Id)
    BEGIN
        THROW 52602, N'Số điện thoại này đã được sử dụng bởi bệnh nhân khác. Vui lòng nhập số điện thoại khác.', 1;
        RETURN;
    END

    DECLARE @GeneratedPatientId NVARCHAR(10);
	SET @GeneratedPatientId = 'BN-' + CAST(@Id AS NVARCHAR(10));

	IF EXISTS (SELECT 1 FROM Patient WHERE Id = @Id)
	BEGIN
		UPDATE Patient
        SET PatientId = @GeneratedPatientId,
            FullName = @FullName,
			PhoneNumber = @PhoneNumber,
            Email = @Email,
			MedicalHistory = @MedicalHistory,
			Gender = @Gender,
			Address = @Address,
			DateOfBirth = @DateOfBirth,
			Allergies = @Allergies
		WHERE Id = @Id
	END
	ELSE
	BEGIN
	    INSERT INTO Patient(PatientId, Id, FullName, PhoneNumber, MedicalHistory, Gender, Address, DateOfBirth, Allergies, Email)
	    VALUES(@GeneratedPatientId, @Id, @FullName, @PhoneNumber, @MedicalHistory, @Gender, @Address, @DateOfBirth, @Allergies, @Email)
	END
END
GO

-- FR-09 | Tao ho so benh an tap trung
CREATE PROC sp_createPatientRecord
(
    @UserId int,
    @isActive bit
)
AS
BEGIN
    SET XACT_ABORT ON;

    DECLARE @GeneratedRecordId NVARCHAR(10);
    DECLARE @PatientId NVARCHAR(10);

    SELECT @PatientId = p.PatientId FROM Patient p WHERE p.Id = @UserId;

    IF @PatientId IS NOT NULL
    BEGIN
        SET @GeneratedRecordId = 'HS' + @PatientId;

        IF EXISTS (SELECT 1 FROM PatientRecord WHERE PatientId = @PatientId)
        BEGIN
            UPDATE PatientRecord
            SET IsActive = @isActive,
                CreatedDate = GETUTCDATE()
            WHERE PatientId = @PatientId;
        END
        ELSE
        BEGIN
            INSERT INTO PatientRecord (RecordId, PatientId, CreatedDate, IsActive)
            VALUES (@GeneratedRecordId, @PatientId, GETUTCDATE(), @isActive);
        END

        SELECT @UserId AS Id;
    END
    ELSE
    BEGIN
        THROW 50000, N'NOT_FOUND: Tài khoản không tồn tại.', 1;
    END
END
GO

-- FR-09 | Xem ho so kham
CREATE PROCEDURE sp_GetPatientRecord
    @UserId INT
AS
BEGIN
    SELECT 
        -- Dữ liệu của Hồ sơ bệnh án
        pr.RecordId, 
        pr.CreatedDate, 
        
        -- Dữ liệu của Bệnh nhân
        p.PatientId, 
        p.Id, 
        p.FullName, 
        p.Email, 
        p.PhoneNumber, 
        p.MedicalHistory, 
        p.Gender, 
        p.Address, 
        p.DateOfBirth, 
        p.Allergies
    FROM PatientRecord pr
    INNER JOIN Patient p ON pr.PatientId = p.PatientId
    WHERE p.Id = @UserId 
      AND pr.IsActive = 1 
END
GO

-- FR-08 | Xoa ho so kham
CREATE PROC sp_deletePatientRecord
(
    @UserId int
)
AS
BEGIN
    SET XACT_ABORT ON;

    IF NOT EXISTS (
        SELECT 1 
        FROM PatientRecord pr
        INNER JOIN Patient p ON pr.PatientId = p.PatientId
        WHERE p.Id = @UserId AND pr.IsActive = 1
    )
    BEGIN
        THROW 50000, N'NOT_FOUND: Hồ sơ bệnh nhân không tồn tại.', 1;
    END

    UPDATE PatientRecord
    SET IsActive = 0
    WHERE PatientId = (
        SELECT PatientId 
        FROM Patient 
        WHERE Id = @UserId
    );
END
GO
-- FR-03 | Cap nhat mat khau
CREATE PROC sp_updatePassword
(
    @Id int,
    @Password nvarchar(100)
)
AS
BEGIN
    UPDATE [User]
    SET Password = @Password
    WHERE Id = @Id;

    IF @@ROWCOUNT = 0
    BEGIN
        THROW 51004, N'ACCOUNT_NOT_FOUND: Tài khoản không tồn tại', 1;
    END

    SELECT Username FROM [User] WHERE Id = @Id;
END
GO
-- FR-04 | Xoa tai khoan
CREATE PROC sp_deleteAccount
(
    @Id int,
    @isActive bit
)
AS
BEGIN
    SET XACT_ABORT ON;

    BEGIN TRAN;

    UPDATE [User]
    SET isActive = @isActive 
    WHERE Id = @Id;

    IF @@ROWCOUNT = 0
    BEGIN
        THROW 51004, N'ACCOUNT_NOT_FOUND: Tài khoản không tồn tại', 1;
    END

    IF EXISTS (SELECT 1 FROM [User] WHERE Id = @Id AND RoleId = N'VT-04')
    BEGIN
        UPDATE PatientRecord
        SET IsActive = @isActive
        WHERE PatientId IN (
            SELECT PatientId 
            FROM Patient
            WHERE Id = @Id
        );
    END

    COMMIT TRAN;
END
GO

-- FR-05 | Tao tai khoan nhan vien theo vai tro
CREATE PROCEDURE sp_insertAccount
    @Username VARCHAR(50),
    @Password VARCHAR(255),
    @RoleId VARCHAR(10),
    @IsActive BIT,
    @FullName NVARCHAR(100),
    @Email VARCHAR(100) 
AS
BEGIN
    IF EXISTS (SELECT 1 FROM [User] WHERE Username = @Username)
    BEGIN
        THROW 51003, N'Tên đăng nhập đã tồn tại', 1;
    END

    IF EXISTS (
    SELECT 1 FROM [Admin] WHERE Email = @Email UNION ALL
    SELECT 1 FROM [Doctor] WHERE Email = @Email UNION ALL
    SELECT 1 FROM [Receptionist] WHERE Email = @Email UNION ALL
    SELECT 1 FROM [Patient] WHERE Email = @Email
)
BEGIN
    THROW 52601, N'Email_Already_Exists', 1;
END

    BEGIN TRAN;
    BEGIN TRY
        INSERT INTO [User] (Username, Password, RoleId, IsActive)
        VALUES (@Username, @Password, @RoleId, @IsActive);

        DECLARE @NewUserId INT = SCOPE_IDENTITY();
        DECLARE @NewIdAccount NVARCHAR(10);
        DECLARE @NextNumber INT;
        
        IF @RoleId = 'VT-01' 
        BEGIN
            SELECT @NextNumber = ISNULL(MAX(CAST(SUBSTRING(AdminId, CHARINDEX('-', AdminId) + 1, LEN(AdminId)) AS INT)), 0) + 1 
            FROM [Admin] WITH (UPDLOCK, HOLDLOCK)
            WHERE AdminId LIKE 'AD-%'; 
            
            SET @NewIdAccount = 'AD-' + CAST(@NextNumber AS NVARCHAR(7));

            INSERT INTO [Admin] (AdminId, AdminName, Id, Email)
            VALUES (@NewIdAccount, @FullName, @NewUserId, @Email);
        END
        
        ELSE IF @RoleId = 'VT-02' 
        BEGIN
            SELECT @NextNumber = ISNULL(MAX(CAST(SUBSTRING(DoctorId, CHARINDEX('-', DoctorId) + 1, LEN(DoctorId)) AS INT)), 0) + 1 
            FROM [Doctor] WITH (UPDLOCK, HOLDLOCK)
            WHERE DoctorId LIKE 'BS-%'; 
            
            SET @NewIdAccount = 'BS-' + CAST(@NextNumber AS NVARCHAR(7));

            INSERT INTO [Doctor] (DoctorId, DoctorName, Id, Email)
            VALUES (@NewIdAccount, @FullName, @NewUserId, @Email);
        END
        
        ELSE IF @RoleId = 'VT-03' 
        BEGIN
            SELECT @NextNumber = ISNULL(MAX(CAST(SUBSTRING(ReceptionistId, CHARINDEX('-', ReceptionistId) + 1, LEN(ReceptionistId)) AS INT)), 0) + 1 
            FROM [Receptionist] WITH (UPDLOCK, HOLDLOCK)
            WHERE ReceptionistId LIKE 'LT-%';
            
            SET @NewIdAccount = 'LT-' + CAST(@NextNumber AS NVARCHAR(7));

            INSERT INTO [Receptionist] (ReceptionistId, ReceptionistName, Id, Email)
            VALUES (@NewIdAccount, @FullName, @NewUserId, @Email);
        END
        
        SELECT @NewUserId AS InsertedId;

        COMMIT TRAN;
    END TRY
    BEGIN CATCH
        ROLLBACK TRAN;
        THROW;
    END CATCH
END
GO

-- FR-05 | Khai bao chuyen khoa cho bac si
CREATE PROC sp_registerSpecialty
(
    @UserId int,
    @SpecialtyId nvarchar(10)
)
AS
BEGIN
    UPDATE Doctor
    SET SpecialtyId = @SpecialtyId
    WHERE Id = @UserId
END
GO

-- FR-06 | Quan ly lich lam viec, ngay nghi va suc chua khung gio
CREATE PROCEDURE sp_registerSchedule
    @DoctorId NVARCHAR(10) = NULL,  
    @UserId INT = NULL,                     
    @Date DATE,
    @DayOff NVARCHAR(500),
    @StartTime TIME(7),
    @EndTime TIME(7),
    @MaxSlots INT
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @FinalDoctorId NVARCHAR(10) = @DoctorId;
        DECLARE @ActualDoctorIdFromUser NVARCHAR(10);

        IF @UserId IS NOT NULL
        BEGIN
            SELECT @ActualDoctorIdFromUser = DoctorId 
            FROM Doctor WITH (UPDLOCK, HOLDLOCK)
            WHERE Id = @UserId;

            IF @ActualDoctorIdFromUser IS NULL
            BEGIN
                ROLLBACK TRANSACTION;
                THROW 50004, 'UNAUTHORIZED: Tài khoản không có quyền đăng ký lịch làm việc.', 1;
                RETURN;
            END

            IF @FinalDoctorId IS NOT NULL AND @FinalDoctorId <> @ActualDoctorIdFromUser
            BEGIN
                ROLLBACK TRANSACTION;
                THROW 50004, N'UNAUTHORIZED: Bạn không có quyền sửa lịch làm việc của bác sĩ khác!', 1;
                RETURN;
            END
            
            SET @FinalDoctorId = @ActualDoctorIdFromUser;
        END
        ELSE IF @FinalDoctorId IS NOT NULL
        BEGIN
            IF NOT EXISTS (SELECT 1 FROM Doctor WITH (UPDLOCK, HOLDLOCK) WHERE DoctorId = @FinalDoctorId)
            BEGIN
                SET @FinalDoctorId = NULL;
            END
        END

        IF @FinalDoctorId IS NULL
        BEGIN
            ROLLBACK TRANSACTION;
            THROW 50000, N'DOCTOR_NOT_FOUND: Không tìm thấy thông tin bác sĩ hợp lệ hoặc bạn không có quyền thực hiện thao tác này.', 1;
            RETURN;
        END

        IF @StartTime >= @EndTime OR @MaxSlots <= 0
        BEGIN
            ROLLBACK TRANSACTION;
            THROW 50000, N'BAD_REQUEST: Thời gian bắt đầu phải nhỏ hơn thời gian kết thúc và số lượt khám phải lớn hơn 0.', 1;
            RETURN;
        END

        IF @DayOff IS NOT NULL AND LTRIM(RTRIM(@DayOff)) <> N''
        BEGIN
            DECLARE @FormattedDate VARCHAR(10) = CONVERT(VARCHAR(10), @Date, 120);
            
            IF EXISTS (
                SELECT 1 FROM STRING_SPLIT(@DayOff, ',') 
                WHERE LTRIM(RTRIM(value)) = @FormattedDate
            )
            BEGIN
                ROLLBACK TRANSACTION;
                THROW 50001, N'DAYOFF_CONFLICT: Ngày đăng ký trùng với ngày nghỉ', 1;
                RETURN;
            END
        END

        UPDATE Doctor
        SET DayOff = @DayOff
        WHERE DoctorId = @FinalDoctorId;

        IF EXISTS (
            SELECT 1 FROM TimeSlot WITH (UPDLOCK, HOLDLOCK)
            WHERE DoctorId = @FinalDoctorId
              AND Date = @Date
              AND (
                  (@StartTime >= StartTime AND @StartTime < EndTime) OR
                  (@EndTime > StartTime AND @EndTime <= EndTime) OR
                  (@StartTime <= StartTime AND @EndTime >= EndTime)
              )
        )
        BEGIN
            ROLLBACK TRANSACTION;
            THROW 50003, N'TIMESLOT_CONFLICT: Khung giờ làm việc này đã được đăng ký trước đó trong ngày.', 1;
            RETURN;
        END

        DECLARE @NextSeq INT;
        SELECT @NextSeq = ISNULL(MAX(CAST(SUBSTRING(TimeSlotId, 4, 10) AS INT)), 0) + 1
        FROM TimeSlot WITH (UPDLOCK, HOLDLOCK)
        WHERE TimeSlotId LIKE 'TS-%';

        DECLARE @NewTimeSlotId NVARCHAR(10) = 'TS-' + CAST(@NextSeq AS VARCHAR(10));

        INSERT INTO TimeSlot (TimeSlotId, DoctorId, StartTime, EndTime, MaxSlots, BookedSlots, Date)
        VALUES (
            @NewTimeSlotId, 
            @FinalDoctorId, 
            @StartTime, 
            @EndTime, 
            @MaxSlots, 
            0, 
            @Date
        );

        DECLARE @NextLogSeq INT;
        SELECT @NextLogSeq = ISNULL(MAX(CAST(SUBSTRING(LogId, 5, LEN(LogId)) AS INT)), 0) + 1 FROM dbo.SystemLog WITH (UPDLOCK, HOLDLOCK) WHERE LogId LIKE 'LOG-%';
        DECLARE @LogId NVARCHAR(20) = 'LOG-' + CASE WHEN @NextLogSeq < 1000 THEN RIGHT('000' + CAST(@NextLogSeq AS VARCHAR(10)), 3) ELSE CAST(@NextLogSeq AS VARCHAR(10)) END;
        
        DECLARE @LogUserId INT = @UserId;
        IF @LogUserId IS NULL
        BEGIN
            SELECT @LogUserId = Id FROM Doctor WHERE DoctorId = @FinalDoctorId;
        END

        INSERT INTO dbo.SystemLog (LogId, Id, Content, Timestamp)
        VALUES (
            @LogId,
            @LogUserId,
            N'Bác sĩ đăng ký lịch làm việc thành công (Mã khung giờ: ' + @NewTimeSlotId + N' vào ngày ' + CONVERT(NVARCHAR(10), @Date, 120) + N')',
            SYSDATETIME()
        );

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

-- FR-10 | Dat lich kham; BR-01, BR-02, BR-03
CREATE PROCEDURE sp_BookingAppointment
    @AppointmentId NVARCHAR(10) = NULL,
    @Id INT = NULL,                                   
    @FullName NVARCHAR(50) = NULL,       
    @PhoneNumber NVARCHAR(15) = NULL,      
    @Email NVARCHAR(100) = NULL,             
    @Gender NVARCHAR(10) = NULL,     
    @DateOfBirth DATE = NULL,              
    @Address NVARCHAR(100) = NULL,   
    @TimeSlotId NVARCHAR(10),
    @StatusId NVARCHAR(10),                 
    @MedicalHistory NVARCHAR(100) = NULL,
    @GuestPasswordHash NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        IF @AppointmentId IS NULL OR LTRIM(RTRIM(@AppointmentId)) = ''
        BEGIN
            DECLARE @NextApptNum INT = 1;
            SELECT @NextApptNum = ISNULL(MAX(TRY_CAST(SUBSTRING(AppointmentId, 4, LEN(AppointmentId)) AS INT)), 0) + 1
            FROM Appointment WITH (UPDLOCK, HOLDLOCK) 
            WHERE AppointmentId LIKE 'LH-%';
            
            SET @AppointmentId = 'LH-' + RIGHT('00' + CAST(@NextApptNum AS VARCHAR(10)), 3);
        END
        ELSE
        BEGIN
            WHILE EXISTS (SELECT 1 FROM Appointment WHERE AppointmentId = @AppointmentId)
            BEGIN
                DECLARE @CurrentNum INT = TRY_CAST(SUBSTRING(@AppointmentId, 4, LEN(@AppointmentId)) AS INT);
                SET @AppointmentId = 'LH-' + RIGHT('00' + CAST(ISNULL(@CurrentNum, 0) + 1 AS VARCHAR(10)), 3);
            END
        END
        
        DECLARE @ResolvedPatientId NVARCHAR(20);
        DECLARE @LogUserId INT = @Id;
        DECLARE @CallerRoleId NVARCHAR(10) = NULL;

        IF @Id IS NOT NULL AND @Id > 0
        BEGIN
            SELECT @CallerRoleId = RoleId FROM [User] WHERE Id = @Id;
        END

        IF @CallerRoleId = 'VT-04'
        BEGIN
            SELECT @ResolvedPatientId = p.PatientId 
            FROM Patient p
            WHERE p.Id = @Id;

            IF @ResolvedPatientId IS NULL
                THROW 50004, N'UNAUTHORIZED: Tài khoản bệnh nhân chưa có hồ sơ.', 1;
        END
        ELSE
        BEGIN
            SELECT TOP 1 @ResolvedPatientId = PatientId 
            FROM Patient WITH (UPDLOCK, HOLDLOCK)
            WHERE (@PhoneNumber IS NOT NULL AND LTRIM(RTRIM(@PhoneNumber)) <> '' AND PhoneNumber = @PhoneNumber)
               OR (@Email IS NOT NULL AND LTRIM(RTRIM(@Email)) <> '' AND Email = @Email);

            IF @ResolvedPatientId IS NULL
            BEGIN
                IF @GuestPasswordHash IS NULL 
                    SET @GuestPasswordHash = N'DEFAULT_HASH_AWAITING_REPLACE'; 

                DECLARE @NewUsername NVARCHAR(100) = COALESCE(NULLIF(LTRIM(RTRIM(@PhoneNumber)), ''), NULLIF(LTRIM(RTRIM(@Email)), ''), CAST(NEWID() AS NVARCHAR(36)));

                INSERT INTO [User] (Username, Password, RoleId, IsActive)
                VALUES (@NewUsername, @GuestPasswordHash, 'VT-04', 1);
                
                DECLARE @NewUserId INT = SCOPE_IDENTITY();
                IF @LogUserId IS NULL SET @LogUserId = @NewUserId;
                
                DECLARE @NextPatientNum INT = 1;
                SELECT @NextPatientNum = ISNULL(MAX(TRY_CAST(SUBSTRING(PatientId, 4, LEN(PatientId)) AS INT)), 0) + 1
                FROM Patient WITH (UPDLOCK, HOLDLOCK) 
                WHERE PatientId LIKE 'BN-%';
                
                SET @ResolvedPatientId = 'BN-' + CAST(@NextPatientNum AS VARCHAR(10));
                
                INSERT INTO Patient (PatientId, Id, FullName, PhoneNumber, Email, Gender, DateOfBirth, Address, MedicalHistory)
                VALUES (@ResolvedPatientId, @NewUserId, @FullName, @PhoneNumber, @Email, @Gender, @DateOfBirth, @Address, @MedicalHistory);
            END
        END

        IF EXISTS (
            SELECT 1
            FROM Appointment
            WHERE PatientId = @ResolvedPatientId 
              AND LTRIM(RTRIM(TimeSlotId)) = LTRIM(RTRIM(@TimeSlotId))
              AND StatusId NOT IN ('S-05', 'S-06') 
        )
            THROW 50001, N'SHIFT_OVERLAP: Bệnh nhân đã có lịch hẹn đang hoạt động trong khung giờ này.', 1;

        DECLARE @CurrentBooked INT;
        DECLARE @MaxSlots INT;

     SELECT @CurrentBooked = ISNULL(BookedSlots, 0), @MaxSlots = ISNULL(MaxSlots, 0)
        FROM TimeSlot WITH (UPDLOCK, HOLDLOCK)
        WHERE LTRIM(RTRIM(TimeSlotId)) = LTRIM(RTRIM(@TimeSlotId))
         AND (
              Date > CAST(GETDATE() AS DATE) 
              OR (Date = CAST(GETDATE() AS DATE) AND StartTime > CAST(GETDATE() AS TIME))
             );

        IF @@ROWCOUNT = 0
            THROW 50000, N'NOT_FOUND: Không tìm thấy khung giờ khám hoặc khung giờ đã qua.', 1;

        DECLARE @FinalStatusId NVARCHAR(10) = @StatusId;
        DECLARE @IsWaitlist BIT = 0;

        IF @CurrentBooked >= @MaxSlots
        BEGIN
            SET @FinalStatusId = 'S-07';
            SET @IsWaitlist = 1;
        END
        ELSE
        BEGIN
            UPDATE TimeSlot
            SET BookedSlots = ISNULL(BookedSlots, 0) + 1
            WHERE LTRIM(RTRIM(TimeSlotId)) = LTRIM(RTRIM(@TimeSlotId));
        END

        INSERT INTO Appointment (AppointmentId, TimeSlotId, PatientId, StatusId)
        VALUES (@AppointmentId, LTRIM(RTRIM(@TimeSlotId)), @ResolvedPatientId, @FinalStatusId);

        DECLARE @NextLogSeq INT;
        SELECT @NextLogSeq = ISNULL(MAX(CAST(SUBSTRING(LogId, 5, LEN(LogId)) AS INT)), 0) + 1 FROM dbo.SystemLog WITH (UPDLOCK, HOLDLOCK) WHERE LogId LIKE 'LOG-%';
        DECLARE @LogId NVARCHAR(20) = 'LOG-' + CASE WHEN @NextLogSeq < 1000 THEN RIGHT('000' + CAST(@NextLogSeq AS VARCHAR(10)), 3) ELSE CAST(@NextLogSeq AS VARCHAR(10)) END;
        DECLARE @LogContent NVARCHAR(1000);

        IF @IsWaitlist = 1
            SET @LogContent = N'Bệnh nhân đã được xếp vào hàng chờ do khung giờ khám đã đầy (Mã lịch: ' + @AppointmentId + N', Khung giờ: ' + LTRIM(RTRIM(@TimeSlotId)) + N')';
        ELSE
            SET @LogContent = N'Lịch khám đã được tạo thành công (Mã lịch khám: ' + @AppointmentId + N', Khung giờ: ' + LTRIM(RTRIM(@TimeSlotId)) + N')';

        INSERT INTO dbo.SystemLog (LogId, Id, Content, Timestamp)
        VALUES (@LogId, @LogUserId, @LogContent, SYSDATETIME());

        SELECT @AppointmentId AS AppointmentId;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW; 
    END CATCH
END
GO

-- FR-11 | Du lieu lich hen co the tra cuu
CREATE VIEW view_AppointmentInfo
AS
SELECT 
    AppointmentId,
    PatientId,
    StatusId,
    TimeSlotId
FROM Appointment;
GO

-- FR-12 | Huy lich kham; BR-06, BR-07
CREATE PROCEDURE sp_CancelAppointment
    @AppointmentId NVARCHAR(10),
    @TimeSlotId NVARCHAR(10),
    @Id INT, 
    @Content NVARCHAR(1000)
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @OldStatusId NVARCHAR(10);
        SELECT @OldStatusId = StatusId FROM dbo.Appointment WHERE AppointmentId = @AppointmentId;

        IF @OldStatusId IS NULL
            THROW 50000, N'NOT_FOUND: Không tìm thấy lịch khám cần hủy.', 1;

        IF @OldStatusId = 'S-05'
        BEGIN
            COMMIT TRANSACTION;
            RETURN;
        END

        UPDATE Appointment
        SET StatusId = 'S-05'
        WHERE AppointmentId = @AppointmentId; 

        IF @OldStatusId IN ('S-01', 'S-02')
        BEGIN
            UPDATE TimeSlot
            SET BookedSlots = BookedSlots - 1
            WHERE TimeSlotId = @TimeSlotId 
              AND BookedSlots > 0;

            DECLARE @PromotedApptId NVARCHAR(10);
            
            SELECT TOP 1 @PromotedApptId = AppointmentId
            FROM dbo.Appointment
            WHERE TimeSlotId = @TimeSlotId AND StatusId = 'S-07'
            ORDER BY AppointmentId ASC;

            IF @PromotedApptId IS NOT NULL
            BEGIN
                UPDATE dbo.Appointment SET StatusId = 'S-01' WHERE AppointmentId = @PromotedApptId;
                UPDATE dbo.TimeSlot SET BookedSlots = BookedSlots + 1 WHERE TimeSlotId = @TimeSlotId;
                
                SET @Content = @Content + N' | (Hệ thống tự động đẩy lịch chờ ' + @PromotedApptId + N' vào thay thế)';
            END
        END

        DECLARE @NextLogSeq INT;
        SELECT @NextLogSeq = ISNULL(MAX(CAST(SUBSTRING(LogId, 5, LEN(LogId)) AS INT)), 0) + 1 FROM dbo.SystemLog WITH (UPDLOCK, HOLDLOCK) WHERE LogId LIKE 'LOG-%';
        DECLARE @NewLogId NVARCHAR(20) = 'LOG-' + CASE WHEN @NextLogSeq < 1000 THEN RIGHT('000' + CAST(@NextLogSeq AS VARCHAR(10)), 3) ELSE CAST(@NextLogSeq AS VARCHAR(10)) END;

        INSERT INTO SystemLog (LogId, Id, Content, Timestamp)
        VALUES (@NewLogId, @Id, @Content, SYSDATETIME());

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW; 
    END CATCH
END;
GO

-- FR-13 | Cap nhat/doi lich kham; BR-06, BR-07
CREATE PROCEDURE sp_UpdateAppointment
    @OldAppointmentId NVARCHAR(10),
    @PatientId NVARCHAR(10),
    @NewTimeSlotId NVARCHAR(10),
    @UpdatedBy INT, 
    @NewAppointmentId NVARCHAR(10) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        BEGIN TRANSACTION;
        
        DECLARE @CallerRoleId NVARCHAR(10);
        DECLARE @ActualPatientId NVARCHAR(10);

        SELECT @CallerRoleId = RoleId FROM [User] WITH (UPDLOCK, HOLDLOCK) WHERE Id = @UpdatedBy;
        IF @CallerRoleId = 'VT-04'
        BEGIN
            SELECT @ActualPatientId = PatientId FROM Patient WITH (UPDLOCK, HOLDLOCK) WHERE Id = @UpdatedBy;
            IF @ActualPatientId IS NULL OR @ActualPatientId <> @PatientId
            BEGIN
                ROLLBACK TRANSACTION;
                THROW 50004, N'UNAUTHORIZED: Bạn không có quyền cập nhật lịch khám của bệnh nhân khác.', 1;
                RETURN;
            END
        END

        DECLARE @OldStatusId NVARCHAR(10);
        DECLARE @OldTimeSlotId NVARCHAR(10);

        SELECT 
            @OldStatusId = StatusId, 
            @OldTimeSlotId = TimeSlotId
        FROM dbo.Appointment 
        WHERE AppointmentId = @OldAppointmentId AND PatientId = @PatientId;

        IF @@ROWCOUNT = 0
        BEGIN
            ROLLBACK TRANSACTION;
            THROW 50000, N'NOT_FOUND: Không tìm thấy lịch khám hoặc lịch không thuộc về bệnh nhân này.', 1;
            RETURN;
        END

        IF LTRIM(RTRIM(@OldStatusId)) = 'S-05'
        BEGIN
            ROLLBACK TRANSACTION;
            THROW 50000, N'ALREADY_CANCELED: Lịch khám cũ đã bị hủy, không thể cập nhật.', 1;
            RETURN;
        END

        DECLARE @BookedSlots INT;
        DECLARE @MaxSlots INT;
        SELECT @BookedSlots = BookedSlots, @MaxSlots = MaxSlots FROM dbo.TimeSlot WHERE TimeSlotId = @NewTimeSlotId;

        IF @BookedSlots IS NULL OR @MaxSlots IS NULL
        BEGIN
            ROLLBACK TRANSACTION;
            THROW 50000, N'NOT_FOUND: Không tìm thấy khung giờ khám mới.', 1;
            RETURN;
        END

        IF @BookedSlots >= @MaxSlots
        BEGIN
            ROLLBACK TRANSACTION;
            THROW 50002, N'FULL_SLOT: Khung giờ chọn mới đã kín lượt khám, vui lòng chọn giờ khác.', 1;
            RETURN;
        END

        UPDATE dbo.Appointment SET StatusId = 'S-05' WHERE AppointmentId = @OldAppointmentId;
        UPDATE dbo.TimeSlot SET BookedSlots = BookedSlots - 1 WHERE TimeSlotId = @OldTimeSlotId AND BookedSlots > 0;

        DECLARE @LogContent NVARCHAR(1000) = N'Cập nhật lịch khám từ ' + @OldAppointmentId + N' sang ' + @NewAppointmentId;

        DECLARE @PromotedOldApptId NVARCHAR(10);
        SELECT TOP 1 @PromotedOldApptId = AppointmentId
        FROM dbo.Appointment
        WHERE TimeSlotId = @OldTimeSlotId AND StatusId = 'S-07'
        ORDER BY AppointmentId ASC;

        IF @PromotedOldApptId IS NOT NULL
        BEGIN
            UPDATE dbo.Appointment SET StatusId = 'S-01' WHERE AppointmentId = @PromotedOldApptId;
            UPDATE dbo.TimeSlot SET BookedSlots = BookedSlots + 1 WHERE TimeSlotId = @OldTimeSlotId;
            SET @LogContent = @LogContent + N' | Tự động đẩy lịch chờ ' + @PromotedOldApptId + N' vào khung giờ cũ.';
        END

        SET @NewAppointmentId = LEFT('APT' + UPPER(SUBSTRING(REPLACE(CONVERT(NVARCHAR(36), NEWID()), '-', ''), 1, 7)), 10);
        
        INSERT INTO dbo.Appointment (AppointmentId, TimeSlotId, PatientId, StatusId)
        VALUES (@NewAppointmentId, @NewTimeSlotId, @PatientId, 'S-01');

        UPDATE dbo.TimeSlot SET BookedSlots = BookedSlots + 1 WHERE TimeSlotId = @NewTimeSlotId;

        -- 4. Log
        DECLARE @NextLogSeq INT;
        SELECT @NextLogSeq = ISNULL(MAX(CAST(SUBSTRING(LogId, 5, LEN(LogId)) AS INT)), 0) + 1 FROM dbo.SystemLog WITH (UPDLOCK, HOLDLOCK) WHERE LogId LIKE 'LOG-%';
        DECLARE @LogId NVARCHAR(20) = 'LOG-' + CASE WHEN @NextLogSeq < 1000 THEN RIGHT('000' + CAST(@NextLogSeq AS VARCHAR(10)), 3) ELSE CAST(@NextLogSeq AS VARCHAR(10)) END;

        INSERT INTO dbo.SystemLog (LogId, Id, Content, Timestamp)
        VALUES (@LogId, @UpdatedBy, @LogContent, SYSDATETIME());

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 
            ROLLBACK TRANSACTION;
        
        THROW;
    END CATCH
END
GO

-- FR-14 | Xac nhan va cap nhat vong doi lich hen; BR-04, BR-06, BR-07
CREATE PROCEDURE sp_ConfirmAppointment
    @AppointmentId NVARCHAR(10),
    @NewStatusId NVARCHAR(10),
    @UpdatedBy INT
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @CurrentDoctorId NVARCHAR(10);
        SELECT @CurrentDoctorId = LTRIM(RTRIM(DoctorId)) FROM dbo.Doctor WHERE Id = @UpdatedBy;

        DECLARE @OldStatusId NVARCHAR(10);
        DECLARE @ApptDoctorId NVARCHAR(10);

        SELECT 
            @OldStatusId = LTRIM(RTRIM(a.StatusId)),
            @ApptDoctorId = LTRIM(RTRIM(t.DoctorId))
        FROM dbo.Appointment a
        LEFT JOIN dbo.TimeSlot t ON a.TimeSlotId = t.TimeSlotId
        WHERE a.AppointmentId = @AppointmentId;

        IF @OldStatusId IS NULL
        BEGIN
            ROLLBACK TRANSACTION;
            THROW 50000, N'NOT_FOUND: Không tìm thấy lịch khám trong hệ thống.', 1;
        END

        SET @NewStatusId = LTRIM(RTRIM(@NewStatusId));

        IF @OldStatusId = @NewStatusId
        BEGIN
            COMMIT TRANSACTION;
            RETURN;
        END

        IF @CurrentDoctorId IS NOT NULL AND @CurrentDoctorId <> '' AND @ApptDoctorId <> @CurrentDoctorId
        BEGIN
            ROLLBACK TRANSACTION;
            THROW 50000, N'UNAUTHORIZED_DOCTOR: Bạn không được phép thao tác trên lịch hẹn của bác sĩ khác.', 1;
        END

        IF @NewStatusId = 'S-02'
        BEGIN
            IF @OldStatusId <> 'S-01'
            BEGIN
                ROLLBACK TRANSACTION;
                THROW 50000, N'INVALID_STATUS: Lịch khám phải ở trạng thái [Chờ xác nhận] mới có thể chuyển sang [Đã xác nhận].', 1;
            END
        END
        ELSE IF @NewStatusId = 'S-03'
        BEGIN
            IF @OldStatusId <> 'S-02'
            BEGIN
                ROLLBACK TRANSACTION;
                THROW 50000, N'INVALID_STATUS: Lịch khám phải ở trạng thái [Đã xác nhận] mới có thể chuyển sang [Đã khám].', 1;
            END
        END
        ELSE IF @NewStatusId = 'S-04'
        BEGIN
            IF @OldStatusId <> 'S-03'
            BEGIN
                ROLLBACK TRANSACTION;
                THROW 50000, N'INVALID_STATUS: Lịch khám phải ở trạng thái [Đã khám] mới có thể chuyển sang [Hoàn tất].', 1;
            END
        END
        ELSE
        BEGIN
            ROLLBACK TRANSACTION;
            THROW 50000, 'INVALID_STATUS: Trạng thái mới không hợp lệ hoặc không tuân thủ đúng quy trình.', 1;
        END

        UPDATE dbo.Appointment
        SET StatusId = @NewStatusId
        WHERE AppointmentId = @AppointmentId;

        DECLARE @NextLogSeq INT;
        SELECT @NextLogSeq = ISNULL(MAX(CAST(SUBSTRING(LogId, 5, LEN(LogId)) AS INT)), 0) + 1 FROM dbo.SystemLog WITH (UPDLOCK, HOLDLOCK) WHERE LogId LIKE 'LOG-%';
        DECLARE @LogId NVARCHAR(20) = 'LOG-' + CASE WHEN @NextLogSeq < 1000 THEN RIGHT('000' + CAST(@NextLogSeq AS VARCHAR(10)), 3) ELSE CAST(@NextLogSeq AS VARCHAR(10)) END;
        DECLARE @LogContent NVARCHAR(1000) = N'Chuyển trạng thái lịch ' + @AppointmentId + N' từ ' + @OldStatusId + N' sang ' + @NewStatusId;

        INSERT INTO dbo.SystemLog (LogId, Id, Content, Timestamp)
        VALUES (@LogId, @UpdatedBy, @LogContent, SYSDATETIME());

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 
            ROLLBACK TRANSACTION;
        
        THROW;
    END CATCH
END
GO

-- FR-15 | Ghi phieu kham va chi dinh can lam sang; BR-07, BR-08
CREATE PROCEDURE sp_CreateExaminationForm
    @AppointmentId NVARCHAR(10),
    @Diagnosis NVARCHAR(100),
    @LabTestRequest NVARCHAR(100) = NULL,
    @LabTestResult NVARCHAR(100) = NULL,
    @UserId INT, 
    @NewFormId NVARCHAR(10) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @CurrentDoctorId NVARCHAR(10);
        SELECT @CurrentDoctorId = LTRIM(RTRIM(DoctorId)) FROM dbo.Doctor WHERE Id = @UserId;
        
        IF @CurrentDoctorId IS NULL 
        BEGIN
            ROLLBACK TRANSACTION;
            THROW 50000, N'UNAUTHORIZED_DOCTOR: Tài khoản này chưa được liên kết với hồ sơ bác sĩ.', 1;
            RETURN;
        END

        DECLARE @ApptDoctorId NVARCHAR(10);
        DECLARE @CurrentStatusId NVARCHAR(10);
        
        SELECT 
            @ApptDoctorId = LTRIM(RTRIM(t.DoctorId)), 
            @CurrentStatusId = LTRIM(RTRIM(a.StatusId))
        FROM dbo.Appointment a 
        INNER JOIN dbo.TimeSlot t ON a.TimeSlotId = t.TimeSlotId
        WHERE a.AppointmentId = @AppointmentId;

        IF @@ROWCOUNT = 0 
        BEGIN
            ROLLBACK TRANSACTION;
            THROW 50000, N'NOT_FOUND: Không tìm thấy lịch khám trong hệ thống.', 1;
            RETURN;
        END
            
       IF @CurrentStatusId = 'S-01' 
        BEGIN
            ROLLBACK TRANSACTION;
            THROW 50000, N'INVALID_STATUS: Lịch khám chưa được xác nhận, không thể ghi phiếu khám.', 1;
            RETURN;
        END
            
        IF @ApptDoctorId <> @CurrentDoctorId 
        BEGIN
            ROLLBACK TRANSACTION;
            THROW 50000, N'UNAUTHORIZED_DOCTOR: Bạn không được phép ghi phiếu khám cho bệnh nhân của bác sĩ khác.', 1;
            RETURN;
        END

        DECLARE @NextId INT;
        SELECT @NextId = ISNULL(MAX(CAST(SUBSTRING(FormId, 4, LEN(FormId)) AS INT)), 0) + 1 
        FROM dbo.ExaminationForm 
        WHERE FormId LIKE 'PK-%'; 

        SET @NewFormId = 'PK-' + RIGHT('000' + CAST(@NextId AS VARCHAR(3)), 3);

        INSERT INTO dbo.ExaminationForm (FormId, AppointmentId, Diagnosis, LabTestRequest, LabTestResult)
        VALUES (@NewFormId, @AppointmentId, @Diagnosis, @LabTestRequest, @LabTestResult);

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

-- FR-11 | Xem chi tiet lich hen; BR-08
CREATE PROCEDURE sp_GetPatientAppointment
    @AppointmentId NVARCHAR(10), 
    @UserId INT                  
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        DECLARE @OwnerId INT;

        SELECT @OwnerId = p.Id
        FROM dbo.Appointment a
        INNER JOIN dbo.Patient p ON a.PatientId = p.PatientId
        WHERE a.AppointmentId = @AppointmentId;

        IF @OwnerId IS NOT NULL AND @OwnerId <> @UserId
        BEGIN
            THROW 50001, N'UNAUTHORIZED: Bạn không có quyền xem chi tiết lịch khám của người khác!', 1;
        END

        SELECT 
            a.AppointmentId,
            d.DoctorName, 
            ts.[Date] AS AppointmentDate,
            ts.StartTime,
            ts.EndTime,
            s.StatusName
        FROM 
            dbo.Appointment a
        LEFT JOIN 
            dbo.TimeSlot ts ON a.TimeSlotId = ts.TimeSlotId
        LEFT JOIN 
            dbo.Doctor d ON ts.DoctorId = d.DoctorId 
        LEFT JOIN 
            dbo.Status s ON a.StatusId = s.StatusId
        WHERE 
            a.AppointmentId = @AppointmentId; 

    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

-- FR-16 | Ke don thuoc theo danh muc; BR-07, BR-08
CREATE TYPE dbo.PrescriptionDetailType AS TABLE
(
    MedicineId NVARCHAR(10),     
    Dosage NVARCHAR(255),        
    PrescribedQuantity INT         
)
GO

CREATE PROCEDURE sp_CreatePrescription
    @FormId NVARCHAR(10),
    @UserId INT, 
    @Medicines dbo.PrescriptionDetailType READONLY
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;

        IF EXISTS (SELECT 1 FROM @Medicines WHERE PrescribedQuantity <= 0)
        BEGIN
            ROLLBACK TRANSACTION;
            THROW 50004, N'INVALID_QUANTITY: Số lượng thuốc kê đơn bắt buộc phải lớn hơn 0!', 1;
            RETURN;
        END


        IF EXISTS (
            SELECT 1 FROM @Medicines requested
            LEFT JOIN dbo.Medicine medicine ON medicine.MedicineId = requested.MedicineId
            WHERE medicine.MedicineId IS NULL
        )
        BEGIN
            ROLLBACK TRANSACTION;
            THROW 50000, N'NOT_FOUND: Không tìm thấy thuốc trong danh mục.', 1;
            RETURN;
        END

        IF NOT EXISTS (SELECT 1 FROM dbo.ExaminationForm WHERE FormId = @FormId)
        BEGIN
            ROLLBACK TRANSACTION;
            THROW 50000, N'NOT_FOUND: Không tìm thấy phiếu khám.', 1;
            RETURN;
        END

        IF NOT EXISTS (
            SELECT 1 
            FROM dbo.ExaminationForm ef
            INNER JOIN dbo.Appointment a ON ef.AppointmentId = a.AppointmentId
            INNER JOIN dbo.TimeSlot ts ON a.TimeSlotId = ts.TimeSlotId 
            INNER JOIN dbo.Doctor d ON ts.DoctorId = d.DoctorId
            WHERE ef.FormId = @FormId AND d.Id = @UserId
        )
        BEGIN
            ROLLBACK TRANSACTION;
            THROW 50001, N'DOCTOR_NOT_AUTHORIZED: Bạn không được phân công phụ trách phiếu khám này, từ chối truy cập!', 1;
            RETURN;
        END

        DECLARE @NextId INT;
        SELECT @NextId = ISNULL(MAX(CAST(SUBSTRING(PrescriptionId, 4, LEN(PrescriptionId)) AS INT)), 0) + 1 
        FROM dbo.Prescription 
        WHERE PrescriptionId LIKE 'DT-%';

        DECLARE @PrescriptionId NVARCHAR(10) = 'DT-' + RIGHT('000' + CAST(@NextId AS VARCHAR(3)), 3);
  
        DECLARE @NextLogSeq INT;
        SELECT @NextLogSeq = ISNULL(MAX(CAST(SUBSTRING(LogId, 5, LEN(LogId)) AS INT)), 0) + 1 FROM dbo.SystemLog WITH (UPDLOCK, HOLDLOCK) WHERE LogId LIKE 'LOG-%';
        DECLARE @LogId NVARCHAR(20) = 'LOG-' + CASE WHEN @NextLogSeq < 1000 THEN RIGHT('000' + CAST(@NextLogSeq AS VARCHAR(10)), 3) ELSE CAST(@NextLogSeq AS VARCHAR(10)) END;

        INSERT INTO dbo.Prescription (PrescriptionId, FormId, PrescribedDate)
        VALUES (@PrescriptionId, @FormId, SYSDATETIME());

        INSERT INTO dbo.PrescriptionDetail (PrescriptionId, MedicineId, Dosage, PrescribedQuantity)
        SELECT @PrescriptionId, MedicineId, Dosage, PrescribedQuantity FROM @Medicines;

        UPDATE m
        SET m.StockQuantity = m.StockQuantity - d.PrescribedQuantity
        FROM dbo.Medicine m
        INNER JOIN @Medicines d ON m.MedicineId = d.MedicineId;

        IF EXISTS (SELECT 1 FROM dbo.Medicine m INNER JOIN @Medicines d ON m.MedicineId = d.MedicineId WHERE m.StockQuantity < 0)
        BEGIN
            ROLLBACK TRANSACTION;
            THROW 50003, N'OUT_OF_STOCK: Số lượng tồn kho không đủ để kê đơn!', 1;
            RETURN;
        END

        INSERT INTO dbo.SystemLog (LogId, Id, Content, Timestamp)
        VALUES (
            @LogId, 
            @UserId, 
            N'Đã kê đơn thuốc thành công (Mã đơn: ' + @PrescriptionId + N' cho phiếu khám: ' + @FormId + N')', 
            SYSDATETIME()
        );

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

-- FR-17 | Xem phieu kham va don thuoc; BR-08
CREATE PROCEDURE sp_GetExaminationForm
    @FormId NVARCHAR(10),
    @UserId INT,
    @RoleId NVARCHAR(10)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        IF @RoleId = 'VT-02'
        BEGIN
            IF NOT EXISTS (
                SELECT 1 
                FROM dbo.ExaminationForm ef
                INNER JOIN dbo.Appointment a ON ef.AppointmentId = a.AppointmentId
                INNER JOIN dbo.TimeSlot ts ON a.TimeSlotId = ts.TimeSlotId 
                INNER JOIN dbo.Doctor d ON ts.DoctorId = d.DoctorId
                WHERE ef.FormId = @FormId AND d.Id = @UserId
            )
            BEGIN
                THROW 50001, N'UNAUTHORIZED: Bạn không phải bác sĩ phụ trách phiếu khám này!', 1;
            END
        END
        ELSE IF @RoleId = 'VT-04'
        BEGIN
            IF NOT EXISTS (
                SELECT 1
                FROM dbo.ExaminationForm ef
                INNER JOIN dbo.Appointment a ON ef.AppointmentId = a.AppointmentId
                INNER JOIN dbo.Patient p ON a.PatientId = p.PatientId
                WHERE ef.FormId = @FormId AND p.Id = @UserId 
            )
            BEGIN
                THROW 50001, N'UNAUTHORIZED: Bạn không có quyền xem hồ sơ bệnh án của người khác!', 1;
            END
        END
        SELECT 
            ef.FormId,
            p.FullName,
            d.DoctorName, 
            ef.Diagnosis,
            ef.LabTestRequest,
            ef.LabTestResult
        FROM ExaminationForm ef
        INNER JOIN dbo.Appointment a ON ef.AppointmentId = a.AppointmentId
        INNER JOIN dbo.Patient p ON a.PatientId = p.PatientId
        INNER JOIN dbo.TimeSlot ts ON a.TimeSlotId = ts.TimeSlotId
        INNER JOIN dbo.Doctor d ON ts.DoctorId = d.DoctorId
        WHERE ef.FormId = @FormId;

        SELECT 
            m.MedicineName,
            pd.Dosage,
            pd.PrescribedQuantity
        FROM Prescription p
        INNER JOIN dbo.PrescriptionDetail pd ON p.PrescriptionId = pd.PrescriptionId
        INNER JOIN dbo.Medicine m ON pd.MedicineId = m.MedicineId
        WHERE p.FormId = @FormId;

    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO
-- FR-11 | Xem danh sach lich kham cua benh nhan
CREATE PROCEDURE sp_GetAllPatientAppointments
    @UserId INT
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        SELECT 
            a.AppointmentId,
            d.DoctorName,
            ts.[Date] AS AppointmentDate,
            ts.StartTime,
            ts.EndTime,   
            s.StatusName  
        FROM 
            dbo.[User] u
        INNER JOIN 
            dbo.Patient p ON u.Id = p.Id
        INNER JOIN 
            dbo.Appointment a ON p.PatientId = a.PatientId
        LEFT JOIN 
            dbo.TimeSlot ts ON a.TimeSlotId = ts.TimeSlotId
        LEFT JOIN 
            dbo.Doctor d ON ts.DoctorId = d.DoctorId
        LEFT JOIN 
            dbo.Status s ON a.StatusId = s.StatusId 
        WHERE 
            u.Id = @UserId  
        ORDER BY 
            ts.[Date] DESC, ts.StartTime DESC; 

    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO
-- FR-17 | Xem danh sach phieu kham; BR-08
CREATE PROCEDURE sp_GetAllExaminationForms
    @UserId INT,
    @RoleId NVARCHAR(10)
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        IF @RoleId NOT IN ('VT-02', 'VT-04')
        BEGIN
            THROW 50003, N'UNAUTHORIZED: Vai trò không được phép truy cập!', 1;
        END

        SELECT 
            ef.FormId,
            p.FullName,
            d.DoctorName,
            ts.[Date] AS ExaminationDate,
            st.StatusName AS Status
        FROM 
            dbo.ExaminationForm ef
        INNER JOIN dbo.Appointment a ON ef.AppointmentId = a.AppointmentId
        INNER JOIN dbo.Patient p ON a.PatientId = p.PatientId
        LEFT JOIN dbo.TimeSlot ts ON a.TimeSlotId = ts.TimeSlotId 
        LEFT JOIN dbo.Doctor d ON ts.DoctorId = d.DoctorId
        LEFT JOIN dbo.Status st ON a.StatusId = st.StatusId
        WHERE 
            (@RoleId = 'VT-02' AND d.Id = @UserId) 
            OR 
            (@RoleId = 'VT-04' AND p.Id = @UserId)
        ORDER BY 
            ef.FormId DESC;

    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO
-- FR-06 | Xem khung gio con trong cua bac si
CREATE PROCEDURE sp_GetAvailableSlotsByDoctor
    @DoctorId NVARCHAR(10),
    @UserId INT, 
    @RoleId NVARCHAR(10)
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        IF @RoleId NOT IN ('VT-01', 'VT-03', 'VT-04', '')
        BEGIN
            THROW 50003, N'UNAUTHORIZED: Vai trò của bạn không được phép xem lịch khám!', 1;
        END

        SELECT 
            ts.TimeSlotId,
            ts.Date,
            ts.StartTime,
            ts.EndTime,
            d.DayOff,
            ISNULL(ts.MaxSlots, 0) AS MaxSlots,
            ISNULL(ts.BookedSlots, 0) AS BookedSlots,
            (ISNULL(ts.MaxSlots, 0) - ISNULL(ts.BookedSlots, 0)) AS RemainingSlots,
            
            CASE 
                WHEN ISNULL(ts.BookedSlots, 0) >= ISNULL(ts.MaxSlots, 0) THEN 1 
                ELSE 0 
            END AS IsFull_AllowWaitlist
            
        FROM 
            dbo.TimeSlot ts
        INNER JOIN 
            dbo.Doctor d ON ts.DoctorId = d.DoctorId
        WHERE 
            ts.DoctorId = @DoctorId    
            AND (
                ts.Date > CAST(GETDATE() AS DATE) 
                OR (ts.Date = CAST(GETDATE() AS DATE) AND ts.StartTime > CAST(GETDATE() AS TIME))
            )
            AND ISNULL(ts.MaxSlots, 0) > 0 

            AND (
                d.DayOff IS NULL 
                OR LTRIM(RTRIM(d.DayOff)) = ''
                OR CHARINDEX(CONVERT(VARCHAR(10), ts.Date, 120), d.DayOff) = 0
            )
        ORDER BY 
            ts.Date ASC, 
            ts.StartTime ASC;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

-- FR-05 | Xem bac si theo chuyen khoa
CREATE PROC sp_GetDoctorsBySpecialtyId
(
    @SpecialtyId nvarchar(10)
)
AS
BEGIN
    SELECT d.DoctorId, d.DoctorName
    FROM Doctor d
    INNER JOIN Specialty s ON d.SpecialtyId = s.SpecialtyId
    WHERE d.SpecialtyId = @SpecialtyId
END
GO

-- FR-05 | Xem danh sach chuyen khoa
CREATE PROC sp_GetSpecialtyList
AS
BEGIN
    SELECT SpecialtyId, SpecialtyName
    FROM Specialty
END
GO
-- FR-11 | Xem tat ca lich hen cho le tan/quan tri
CREATE PROC sp_GetAllAppointments
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        SELECT 
            a.AppointmentId,
            p.FullName AS FullName,
            p.Email,        
            p.PhoneNumber,           
            d.DoctorName,
            ts.[Date] AS AppointmentDate,
            ts.StartTime,
            ts.EndTime,   
            s.StatusName  
        FROM 
            dbo.[User] u
        INNER JOIN 
            dbo.Patient p ON u.Id = p.Id
        INNER JOIN 
            dbo.Appointment a ON p.PatientId = a.PatientId
        LEFT JOIN 
            dbo.TimeSlot ts ON a.TimeSlotId = ts.TimeSlotId
        LEFT JOIN 
            dbo.Doctor d ON ts.DoctorId = d.DoctorId
        LEFT JOIN 
            dbo.Status s ON a.StatusId = s.StatusId 
        ORDER BY 
            ts.[Date] DESC, ts.StartTime DESC; 

    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

CREATE NONCLUSTERED INDEX IX_Appointment_AppointmentId 
ON dbo.Appointment (AppointmentId);
GO

-- FR-06 | Xem lich lam viec theo thang cua bac si
CREATE PROCEDURE sp_GetDoctorMonthlySchedule
    @UserId INT,
    @Month INT,
    @Year INT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @DoctorId VARCHAR(50);

    SELECT @DoctorId = DoctorId 
    FROM Doctor 
    WHERE Id = @UserId;

    SELECT DISTINCT CAST([Date] AS DATE) AS WorkDate
    FROM TimeSlot
    WHERE DoctorId = @DoctorId
      AND MONTH([Date]) = @Month
      AND YEAR([Date]) = @Year;

    SELECT DayOff
    FROM Doctor
    WHERE DoctorId = @DoctorId;
END
GO
-- FR-16 | Xem danh muc thuoc
CREATE PROC sp_GetMedicineList
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        SELECT 
            MedicineId, 
            MedicineName, 
            StockQuantity
        FROM 
            Medicine
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO
CREATE PROCEDURE sp_GetUsersIsActiveList
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        SELECT 
            u.Id,
            u.Username,
            u.RoleId,
            r.RoleName,
            u.IsActive,
            COALESCE(a.AdminName, d.DoctorName, rc.ReceptionistName, u.Username) AS FullName,
            COALESCE(a.Email, d.Email, rc.Email, '') AS Email
        FROM 
            dbo.[User] u
        INNER JOIN 
            dbo.[Role] r ON u.RoleId = r.RoleId
        LEFT JOIN 
            dbo.[Admin] a ON u.Id = a.Id
        LEFT JOIN 
            dbo.[Doctor] d ON u.Id = d.Id
        LEFT JOIN 
            dbo.[Receptionist] rc ON u.Id = rc.Id
        WHERE 
            u.IsActive = 1
        ORDER BY 
            u.Id DESC;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO
-- BR-07 | Xem nhat ky thay doi/audit trail
CREATE PROC sp_GetSystemLogs
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        SELECT 
            l.LogId,
            COALESCE(a.AdminName, d.DoctorName, r.ReceptionistName, p.FullName, N'Hệ thống') AS UserName,
            l.Content,
            l.Timestamp
        FROM 
            dbo.SystemLog l
        LEFT JOIN 
            dbo.Admin a ON l.Id = a.Id
        LEFT JOIN 
            dbo.Doctor d ON l.Id = d.Id
        LEFT JOIN 
            dbo.Receptionist r ON l.Id = r.Id
        LEFT JOIN 
            dbo.Patient p ON l.Id = p.Id
        ORDER BY 
            l.Timestamp DESC;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO
-- FR-17 | Xem chi tiet ho so kham theo lich hen; BR-08
CREATE PROC sp_GetExaminationDetailsByAppointmentId
    @AppointmentId NVARCHAR(10),
    @UserId INT
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        DECLARE @PatientId NVARCHAR(10);
        SELECT @PatientId = PatientId FROM dbo.Appointment WHERE AppointmentId = @AppointmentId;

        SELECT 
            e.FormId,
            e.AppointmentId,
            ts.[Date] AS ExaminationDate, 
            e.Diagnosis,
            e.LabTestRequest,
            e.LabTestResult,
            
            m.MedicineName,
            pd.Dosage,
            pd.PrescribedQuantity
        FROM 
            dbo.ExaminationForm e
        LEFT JOIN dbo.Appointment a ON e.AppointmentId = a.AppointmentId
        LEFT JOIN dbo.TimeSlot ts ON a.TimeSlotId = ts.TimeSlotId
        
        LEFT JOIN dbo.Doctor doc ON ts.DoctorId = doc.DoctorId
        
        LEFT JOIN dbo.Prescription p ON e.FormId = p.FormId 
        LEFT JOIN dbo.PrescriptionDetail pd ON p.PrescriptionId = pd.PrescriptionId
        LEFT JOIN dbo.Medicine m ON pd.MedicineId = m.MedicineId
        
        WHERE 
            a.PatientId = @PatientId
            AND doc.Id = @UserId 
        ORDER BY 
            ts.[Date] DESC; 
            
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

-- BR-05 | Xu ly nhac hen/no-show (thoi diem nhac hen can cau hinh them)
CREATE PROCEDURE sp_ProcessRemindersAndNoShows
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        BEGIN TRANSACTION;
        DECLARE @CurrentDateTime DATETIME = GETDATE();
        
        DECLARE @HoldExpirationHours INT = 4; 

        DECLARE @TempExpiredHolds TABLE (
            AppointmentId NVARCHAR(10), 
            PatientName NVARCHAR(100), Email NVARCHAR(100),
            AppointmentDate DATE, StartTime TIME,
            DoctorName NVARCHAR(100), DoctorEmail NVARCHAR(100)
        );

        INSERT INTO @TempExpiredHolds (AppointmentId, PatientName, Email, DoctorName, DoctorEmail)
        SELECT a.AppointmentId, p.FullName, p.Email, d.DoctorName, d.Email
        FROM Appointment a
        INNER JOIN Patient p ON a.PatientId = p.PatientId
        INNER JOIN TimeSlot ts ON a.TimeSlotId = ts.TimeSlotId
        INNER JOIN Doctor d ON ts.DoctorId = d.DoctorId
        WHERE a.StatusId = 'S-01'
          AND DATEADD(second, DATEDIFF(second, '00:00:00', ts.StartTime), CAST(ts.[Date] AS DATETIME)) 
              <= DATEADD(hour, @HoldExpirationHours, @CurrentDateTime); 

        UPDATE a
        SET a.StatusId = 'S-05' 
        FROM Appointment a
        INNER JOIN @TempExpiredHolds t ON a.AppointmentId = t.AppointmentId;


        DECLARE @TempNoShows TABLE (
            AppointmentId NVARCHAR(10), 
            PatientName NVARCHAR(100), Email NVARCHAR(100), 
            AppointmentDate DATE, StartTime TIME, EndTime TIME,
            DoctorName NVARCHAR(100), DoctorEmail NVARCHAR(100)
        );

        INSERT INTO @TempNoShows (AppointmentId, PatientName, Email, AppointmentDate, StartTime, EndTime, DoctorName, DoctorEmail)
        SELECT a.AppointmentId, p.FullName, p.Email, ts.[Date], ts.StartTime, ts.EndTime, d.DoctorName, d.Email
        FROM Appointment a
        INNER JOIN Patient p ON a.PatientId = p.PatientId
        INNER JOIN TimeSlot ts ON a.TimeSlotId = ts.TimeSlotId
        INNER JOIN Doctor d ON ts.DoctorId = d.DoctorId
        WHERE a.StatusId = 'S-02'
          AND DATEADD(second, DATEDIFF(second, '00:00:00', ts.EndTime), CAST(ts.[Date] AS DATETIME)) < @CurrentDateTime;

        UPDATE a 
        SET a.StatusId = 'S-06'
        FROM Appointment a 
        INNER JOIN @TempNoShows t ON a.AppointmentId = t.AppointmentId;


        DECLARE @TempReminders TABLE (
            AppointmentId NVARCHAR(10), 
            PatientName NVARCHAR(100), Email NVARCHAR(100), 
            AppointmentDate DATE, StartTime TIME,
            DoctorName NVARCHAR(100), DoctorEmail NVARCHAR(100)
        );

        INSERT INTO @TempReminders (AppointmentId, PatientName, Email, AppointmentDate, StartTime, DoctorName, DoctorEmail)
        SELECT a.AppointmentId, p.FullName, p.Email, ts.[Date], ts.StartTime, d.DoctorName, d.Email
        FROM Appointment a
        INNER JOIN Patient p ON a.PatientId = p.PatientId  
        INNER JOIN TimeSlot ts ON a.TimeSlotId = ts.TimeSlotId
        INNER JOIN Doctor d ON ts.DoctorId = d.DoctorId
        WHERE a.StatusId = 'S-02'
          AND ISNULL(a.IsReminded, 0) = 0 
          AND DATEADD(second, DATEDIFF(second, '00:00:00', ts.StartTime), CAST(ts.[Date] AS DATETIME)) 
              BETWEEN @CurrentDateTime AND DATEADD(hour, 24, @CurrentDateTime);

        UPDATE a
        SET a.IsReminded = 1
        FROM Appointment a
        INNER JOIN @TempReminders t ON a.AppointmentId = t.AppointmentId;


        SELECT * FROM @TempExpiredHolds;
        SELECT * FROM @TempNoShows;      
        SELECT * FROM @TempReminders;    

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO
-- BR-09 | Bao cao theo bac si/chuyen khoa
CREATE PROCEDURE sp_GetDashboardMetrics
    @StartDate DATE,
    @EndDate DATE,
    @DoctorId NVARCHAR(10) = NULL,
    @SpecialtyId NVARCHAR(10) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @TotalExams INT;
    SELECT @TotalExams = ISNULL(COUNT(1), 0) 
    FROM ExaminationForm ef WITH (NOLOCK)
    INNER JOIN Appointment a WITH (NOLOCK) ON ef.AppointmentId = a.AppointmentId
    INNER JOIN TimeSlot ts WITH (NOLOCK) ON a.TimeSlotId = ts.TimeSlotId
    INNER JOIN Doctor d WITH (NOLOCK) ON ts.DoctorId = d.DoctorId
    WHERE ts.Date BETWEEN @StartDate AND @EndDate
      AND (@DoctorId IS NULL OR ts.DoctorId = @DoctorId)
      AND (@SpecialtyId IS NULL OR d.SpecialtyId = @SpecialtyId);

    DECLARE @TotalAppointments INT;
    DECLARE @NoShowCount INT;
    DECLARE @NoShowRate FLOAT = 0;

    SELECT @TotalAppointments = ISNULL(COUNT(1), 0) 
    FROM Appointment a WITH (NOLOCK)
    INNER JOIN TimeSlot ts WITH (NOLOCK) ON a.TimeSlotId = ts.TimeSlotId
    INNER JOIN Doctor d WITH (NOLOCK) ON ts.DoctorId = d.DoctorId
    WHERE ts.Date BETWEEN @StartDate AND @EndDate
      AND (@DoctorId IS NULL OR ts.DoctorId = @DoctorId)
      AND (@SpecialtyId IS NULL OR d.SpecialtyId = @SpecialtyId);

    SELECT @NoShowCount = ISNULL(COUNT(1), 0) 
    FROM Appointment a WITH (NOLOCK)
    INNER JOIN TimeSlot ts WITH (NOLOCK) ON a.TimeSlotId = ts.TimeSlotId
    INNER JOIN Doctor d WITH (NOLOCK) ON ts.DoctorId = d.DoctorId
    WHERE a.StatusId IN ('S-05', 'S-06') 
      AND ts.Date BETWEEN @StartDate AND @EndDate
      AND (@DoctorId IS NULL OR ts.DoctorId = @DoctorId)
      AND (@SpecialtyId IS NULL OR d.SpecialtyId = @SpecialtyId);
    
    IF @TotalAppointments > 0
        SET @NoShowRate = ROUND((CAST(@NoShowCount AS FLOAT) / @TotalAppointments) * 100, 2);

    DECLARE @TotalUniquePatients INT;
    DECLARE @ReturningPatients INT;
    DECLARE @ReturnRate FLOAT = 0;

    SELECT @TotalUniquePatients = ISNULL(COUNT(DISTINCT a.PatientId), 0) 
    FROM ExaminationForm ef WITH (NOLOCK)
    INNER JOIN Appointment a WITH (NOLOCK) ON ef.AppointmentId = a.AppointmentId
    INNER JOIN TimeSlot ts WITH (NOLOCK) ON a.TimeSlotId = ts.TimeSlotId
    INNER JOIN Doctor d WITH (NOLOCK) ON ts.DoctorId = d.DoctorId
    WHERE ts.Date BETWEEN @StartDate AND @EndDate
      AND (@DoctorId IS NULL OR ts.DoctorId = @DoctorId)
      AND (@SpecialtyId IS NULL OR d.SpecialtyId = @SpecialtyId);

    SELECT @ReturningPatients = ISNULL(COUNT(DISTINCT cur.PatientId), 0)
    FROM (
        SELECT DISTINCT a.PatientId 
        FROM ExaminationForm ef WITH (NOLOCK)
        INNER JOIN Appointment a WITH (NOLOCK) ON ef.AppointmentId = a.AppointmentId
        INNER JOIN TimeSlot ts WITH (NOLOCK) ON a.TimeSlotId = ts.TimeSlotId
        INNER JOIN Doctor d WITH (NOLOCK) ON ts.DoctorId = d.DoctorId
        WHERE ts.Date BETWEEN @StartDate AND @EndDate
          AND (@DoctorId IS NULL OR ts.DoctorId = @DoctorId)
          AND (@SpecialtyId IS NULL OR d.SpecialtyId = @SpecialtyId)
    ) AS cur
    WHERE EXISTS (
        SELECT 1 
        FROM ExaminationForm ef_old WITH (NOLOCK)
        INNER JOIN Appointment a_old WITH (NOLOCK) ON ef_old.AppointmentId = a_old.AppointmentId
        INNER JOIN TimeSlot ts_old WITH (NOLOCK) ON a_old.TimeSlotId = ts_old.TimeSlotId
        WHERE a_old.PatientId = cur.PatientId
          AND ts_old.Date < @StartDate
    );

    IF @TotalUniquePatients > 0
        SET @ReturnRate = ROUND((CAST(@ReturningPatients AS FLOAT) / @TotalUniquePatients) * 100, 2);

    SELECT 
        @TotalExams AS TotalExams,
        @NoShowRate AS NoShowRate,
        @ReturnRate AS ReturnRate;

    SELECT 
        CONVERT(VARCHAR(10), ts.Date, 120) AS ExamDate,
        COUNT(1) AS ExamCount
    FROM ExaminationForm ef WITH (NOLOCK)
    INNER JOIN Appointment a WITH (NOLOCK) ON ef.AppointmentId = a.AppointmentId
    INNER JOIN TimeSlot ts WITH (NOLOCK) ON a.TimeSlotId = ts.TimeSlotId
    INNER JOIN Doctor d WITH (NOLOCK) ON ts.DoctorId = d.DoctorId
    WHERE ts.Date BETWEEN @StartDate AND @EndDate
      AND (@DoctorId IS NULL OR ts.DoctorId = @DoctorId)
      AND (@SpecialtyId IS NULL OR d.SpecialtyId = @SpecialtyId)
    GROUP BY ts.Date
    ORDER BY ExamDate ASC;

    SELECT DoctorId, DoctorName 
    FROM Doctor WITH (NOLOCK)
    WHERE (@SpecialtyId IS NULL OR SpecialtyId = @SpecialtyId);

    SELECT SpecialtyId, SpecialtyName FROM Specialty WITH (NOLOCK);
END
GO

CREATE PROCEDURE sp_ProcessUnsentConfirmations
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @UnsentConfirmations TABLE (
            AppointmentId NVARCHAR(10), 
            PatientName NVARCHAR(100), 
            Email NVARCHAR(100), 
            AppointmentDate DATE, 
            StartTime TIME, 
            DoctorName NVARCHAR(100), 
            DoctorEmail NVARCHAR(100)
        );

        INSERT INTO @UnsentConfirmations
        SELECT 
            a.AppointmentId, p.FullName, p.Email, ts.[Date], ts.StartTime, d.DoctorName, d.Email
        FROM dbo.Appointment a
        INNER JOIN dbo.Patient p ON a.PatientId = p.PatientId
        INNER JOIN dbo.TimeSlot ts ON a.TimeSlotId = ts.TimeSlotId
        INNER JOIN dbo.Doctor d ON ts.DoctorId = d.DoctorId
        WHERE a.StatusId = 'S-02' 
          AND ISNULL(a.IsConfirmEmailSent, 0) = 0;

        UPDATE a
        SET a.IsConfirmEmailSent = 1
        FROM dbo.Appointment a
        INNER JOIN @UnsentConfirmations u ON a.AppointmentId = u.AppointmentId;

        SELECT * FROM @UnsentConfirmations;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

SELECT COUNT(*) AS Total_Stored_Procedures 
FROM sys.procedures;