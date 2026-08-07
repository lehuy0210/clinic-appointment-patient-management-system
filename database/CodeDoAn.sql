USE ClinicSystem
GO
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
		THROW 51004, N'Tài khoản không tồn tại', 1;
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
			MedicalHistory = @MedicalHistory,
			Gender = @Gender,
			Address = @Address,
			DateOfBirth = @DateOfBirth,
			Allergies = @Allergies,
			Email = @Email
		WHERE Id = @Id
	END
	ELSE
	BEGIN
	INSERT INTO Patient(PatientId,Id,FullName,PhoneNumber,MedicalHistory,Gender,Address,DateOfBirth,Allergies,Email)
	VALUES(@GeneratedPatientId,@Id,@FullName,@PhoneNumber,@MedicalHistory,@Gender,@Address,@DateOfBirth,@Allergies,@Email)
	END
END
GO

CREATE PROC sp_createPatientRecord
(
    @UserId int,
	@isActive bit
)
AS
BEGIN
    DECLARE @GeneratedRecordId NVARCHAR(10)
    DECLARE @PatientId NVARCHAR(10)

    SELECT @PatientId = p.PatientId FROM Patient p WHERE p.Id = @UserId;

    IF @PatientId IS NOT NULL
    BEGIN
        IF NOT EXISTS (SELECT 1 FROM PatientRecord WHERE PatientId = @PatientId AND IsActive = 1)
        BEGIN
            SET @GeneratedRecordId = 'HS' + @PatientId;

            INSERT INTO PatientRecord (RecordId, PatientId, CreatedDate, IsActive)
            VALUES (@GeneratedRecordId, @PatientId, GETUTCDATE(), @isActive);

            SELECT @UserId AS Id
        END
    END
    ELSE
    BEGIN
        THROW 51004, N'Tài khoản không tồn tại', 1;
    END
END

GO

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
CREATE PROC sp_deletePatientRecord
(
    @UserId int
)
AS
BEGIN
    UPDATE PatientRecord
    SET IsActive = 0
    WHERE PatientId = (
        SELECT PatientId 
        FROM Patient 
        WHERE Id = @UserId
    )
END

CREATE PROCEDURE sp_InsertAdmin
    @Username VARCHAR(50),
    @Password VARCHAR(255),
    @RoleId VARCHAR(10),
    @IsActive BIT,
    @AdminId VARCHAR(20),
    @AdminName NVARCHAR(100)
AS
BEGIN
    BEGIN TRAN;
    BEGIN TRY
        INSERT INTO [User] (Username, Password, RoleId, IsActive)
        VALUES (@Username, @Password, @RoleId, @IsActive);

        DECLARE @NewUserId INT = SCOPE_IDENTITY();

        INSERT INTO [Admin] (AdminId, AdminName, Id)
        VALUES (@AdminId, @AdminName, @NewUserId);

     COMMIT TRAN;
     END TRY
     BEGIN CATCH
     ROLLBACK TRAN;
     THROW;
END CATCH
END;
GO
CREATE PROC sp_updatePassword
(
	@Id int,
	@Password nvarchar(100)
)
AS
BEGIN
	UPDATE [User]
	SET Password = @Password
	WHERE Id = @Id

    SELECT Username FROM [User] WHERE Id = @Id;
END
GO
CREATE PROC sp_deleteAccount
(
    @Id int,
    @isActive bit
)
AS
BEGIN
    -- Vẫn giữ XACT_ABORT để bảo vệ an toàn cho dữ liệu khi có lỗi
    SET XACT_ABORT ON;

    BEGIN TRAN;

    UPDATE [User]
    SET isActive = @isActive 
    WHERE Id = @Id;

    IF @@ROWCOUNT = 0
    BEGIN
        THROW 51004, N'Tài khoản không tồn tại', 1;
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
CREATE PROCEDURE sp_insertAccount
    @Username VARCHAR(50),
    @Password VARCHAR(255),
    @RoleId VARCHAR(10),
    @IsActive BIT,
    @FullName NVARCHAR(100)
AS
BEGIN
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
            FROM [Admin]
            WHERE AdminId LIKE 'AD-%'; 
            
            SET @NewIdAccount = 'AD-' + CAST(@NextNumber AS NVARCHAR(7));

            INSERT INTO [Admin] (AdminId, AdminName, Id)
            VALUES (@NewIdAccount, @FullName, @NewUserId);
        END
        
        ELSE IF @RoleId = 'VT-02' 
        BEGIN
            SELECT @NextNumber = ISNULL(MAX(CAST(SUBSTRING(DoctorId, CHARINDEX('-', DoctorId) + 1, LEN(DoctorId)) AS INT)), 0) + 1 
            FROM [Doctor]
            WHERE DoctorId LIKE 'BS-%'; 
            
            SET @NewIdAccount = 'BS-' + CAST(@NextNumber AS NVARCHAR(7));

            INSERT INTO [Doctor] (DoctorId, DoctorName, Id)
            VALUES (@NewIdAccount, @FullName, @NewUserId);
        END
        
        ELSE IF @RoleId = 'VT-03' 
        BEGIN
            SELECT @NextNumber = ISNULL(MAX(CAST(SUBSTRING(ReceptionistId, CHARINDEX('-', ReceptionistId) + 1, LEN(ReceptionistId)) AS INT)), 0) + 1 
            FROM [Receptionist]
            WHERE ReceptionistId LIKE 'LT-%';
            
            SET @NewIdAccount = 'LT-' + CAST(@NextNumber AS NVARCHAR(7));

            INSERT INTO [Receptionist] (ReceptionistId, ReceptionistName, Id)
            VALUES (@NewIdAccount, @FullName, @NewUserId);
        END
            SELECT @NewUserId AS InsertedId;

        COMMIT TRAN;
    END TRY
    BEGIN CATCH
        ROLLBACK TRAN;
        THROW;
    END CATCH
END;
GO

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
CREATE PROC sp_registerSchedule
(
    @DoctorId NVARCHAR(10),
    @Date DATE,
    @DayOff NVARCHAR(500),     
    @StartTime TIME(7),        
    @EndTime TIME(7),          
    @MaxSlots INT              
)
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        BEGIN TRAN;

        UPDATE Doctor
        SET DayOff = @DayOff
        WHERE DoctorId = @DoctorId;

        IF EXISTS (
            SELECT 1 
            FROM TimeSlot
            WHERE DoctorId = @DoctorId
              AND [Date] = @Date
              AND StartTime < @EndTime 
              AND EndTime > @StartTime
        )

        -- 3. Tạo TimeSlotId theo ngày (Định dạng: YYMMDD + 4 số thứ tự, tổng 10 ký tự)
        -- CONVERT style 12 sẽ trả về định dạng yymmdd (ví dụ: 260806)
        DECLARE @DatePrefix NVARCHAR(6) = CONVERT(NVARCHAR(6), @Date, 12); 
        DECLARE @NextNumber INT = 1;
        DECLARE @GeneratedTimeSlotId NVARCHAR(10);

        -- Lấy số thứ tự lớn nhất trong ngày đó, khóa dòng để an toàn trong đa luồng
        SELECT @NextNumber = ISNULL(MAX(CAST(RIGHT(TimeSlotId, 4) AS INT)), 0) + 1
        FROM dbo.TimeSlot WITH (UPDLOCK, HOLDLOCK)
        WHERE TimeSlotId LIKE @DatePrefix + '%';

        -- Ghép chuỗi YYMMDD với 4 số thứ tự (Ví dụ: 2608060001)
        SET @GeneratedTimeSlotId = @DatePrefix + RIGHT('0000' + CAST(@NextNumber AS NVARCHAR(4)), 4);

        INSERT INTO TimeSlot (TimeSlotId,DoctorId,[Date], StartTime, EndTime, MaxSlots, BookedSlots)
        VALUES (@GeneratedTimeSlotId,@DoctorId,@Date, @StartTime, @EndTime, @MaxSlots, 0);

        COMMIT TRAN;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRAN;
        THROW;
    END CATCH
END