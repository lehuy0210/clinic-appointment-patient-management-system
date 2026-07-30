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
	INSERT INTO [User](Username,Password,RoleId,isActive)
	VALUES(@Username,@Password,@RoleId,@isActive)
END
GO

INSERT INTO Role(RoleId,RoleName)
VALUES(N'VT-01',N'Quản trị'),
(N'VT-02',N'Bác sĩ'),
(N'VT-03',N'Lễ tân'),
(N'VT-04',N'Bệnh nhân')

ALTER PROC sp_getUserInfo
(
	@AccountIdentifier nvarchar(100)
)
AS
BEGIN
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

CREATE PROC sp_savePatientInfo
(
	@PatientId nvarchar(10),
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
	IF EXISTS (SELECT 1 FROM Patient WHERE Id = @Id)
	BEGIN
		UPDATE Patient
		SET FullName = @FullName,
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
	VALUES(@PatientId,@Id,@FullName,@PhoneNumber,@MedicalHistory,@Gender,@Address,@DateOfBirth,@Allergies,@Email)
	END
END

CREATE FUNCTION dbo.fn_ListPatientRecord (@PatientId NVARCHAR(10))
RETURNS TABLE
AS
RETURN
(
SELECT * FROM PatientRecord
WHERE PatientId = @PatientId
);

CREATE PROC sp_createPatientRecord
(
	@RecordId nvarchar(10),
	@PatientId nvarchar(10),
	@isActive bit
)
AS
BEGIN
IF EXISTS (SELECT 1 FROM PatientRecord WHERE RecordId = @RecordId AND IsActive = 1)
	BEGIN
        RAISERROR(N'Hồ sơ khám này đã được lập từ trước!', 16, 1);
        RETURN;
	END

INSERT INTO PatientRecord (RecordId, PatientId, CreatedDate, IsActive) 
    VALUES (@RecordId, @PatientId, GETDATE(), @isActive);
END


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
END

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

CREATE PROC sp_restoreAccount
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

CREATE PROCEDURE sp_InsertDoctor
    @Username VARCHAR(50),
    @Password VARCHAR(255),
    @RoleId VARCHAR(10),
    @IsActive BIT,
    @DoctorId VARCHAR(20),
    @DoctorName NVARCHAR(100)
AS
BEGIN
    BEGIN TRAN;
    BEGIN TRY
        INSERT INTO [User] (Username, Password, RoleId, IsActive)
        VALUES (@Username, @Password, @RoleId, @IsActive);

        DECLARE @NewUserId INT = SCOPE_IDENTITY();

        INSERT INTO [Doctor] (DoctorId, DoctorName, Id)
        VALUES (@DoctorId, @DoctorName, @NewUserId);

        COMMIT TRAN;
    END TRY
    BEGIN CATCH
        ROLLBACK TRAN;
        THROW;
    END CATCH
END;

CREATE PROCEDURE sp_InsertReceptionist
    @Username VARCHAR(50),
    @Password VARCHAR(255),
    @RoleId VARCHAR(10),
    @IsActive BIT,
    @ReceptionistId VARCHAR(20),
    @ReceptionistName NVARCHAR(100)
AS
BEGIN
    BEGIN TRAN;
    BEGIN TRY
        INSERT INTO [User] (Username, Password, RoleId, IsActive)
        VALUES (@Username, @Password, @RoleId, @IsActive);

        DECLARE @NewUserId INT = SCOPE_IDENTITY();

        INSERT INTO [Receptionist] (ReceptionistId, ReceptionistName, Id)
        VALUES (@ReceptionistId, @ReceptionistName, @NewUserId);

        COMMIT TRAN;
    END TRY
    BEGIN CATCH
        ROLLBACK TRAN;
        THROW;
    END CATCH
END;

GO

SELECT TOP 1 Id FROM [User] WHERE RoleId = N'VT-04' ORDER BY Id DESC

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

INSERT INTO Specialty(SpecialtyId,SpecialtyName)
VALUES(N'CK-01',N'Tim mạch')