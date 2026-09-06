SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

USE master;
GO

ALTER DATABASE ClinicSystem SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
GO

DROP DATABASE ClinicSystem;
GO

CREATE DATABASE ClinicSystem;
GO

USE ClinicSystem;
GO

IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [Medicine] (
    [MedicineId] nvarchar(10) NOT NULL,
    [MedicineName] nvarchar(100) NOT NULL,
    [StockQuantity] int NOT NULL,
    CONSTRAINT [PK_Medicine] PRIMARY KEY ([MedicineId])
);
GO

CREATE TABLE [Role] (
    [RoleId] nvarchar(10) NOT NULL,
    [RoleName] nvarchar(100) NOT NULL,
    CONSTRAINT [PK_Role] PRIMARY KEY ([RoleId])
);
GO

CREATE TABLE [Specialty] (
    [SpecialtyId] nvarchar(10) NOT NULL,
    [SpecialtyName] nvarchar(100) NOT NULL,
    CONSTRAINT [PK_Specialty] PRIMARY KEY ([SpecialtyId])
);
GO

CREATE TABLE [Status] (
    [StatusId] nvarchar(10) NOT NULL,
    [StatusName] nvarchar(100) NOT NULL,
    CONSTRAINT [PK_Status] PRIMARY KEY ([StatusId])
);
GO

CREATE TABLE [User] (
    [Id] int NOT NULL IDENTITY,
    [Username] nvarchar(100) NOT NULL,
    [Password] nvarchar(100) NOT NULL,
    [RoleId] nvarchar(10) NOT NULL,
    [IsActive] bit NOT NULL,
    CONSTRAINT [PK_User] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_User_Role_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [Role] ([RoleId]) ON DELETE CASCADE
);
GO

CREATE TABLE [Admin] (
    [AdminId] nvarchar(10) NOT NULL,
    [AdminName] nvarchar(100) NOT NULL,
    [Id] int NULL,
    CONSTRAINT [PK_Admin] PRIMARY KEY ([AdminId]),
    CONSTRAINT [FK_Admin_User_Id] FOREIGN KEY ([Id]) REFERENCES [User] ([Id])
);
GO

CREATE TABLE [Doctor] (
    [DoctorId] nvarchar(10) NOT NULL,
    [DoctorName] nvarchar(100) NOT NULL,
    [DayOff] nvarchar(500) NOT NULL,
    [SpecialtyId] nvarchar(10) NOT NULL,
    [Id] int NULL,
    CONSTRAINT [PK_Doctor] PRIMARY KEY ([DoctorId]),
    CONSTRAINT [FK_Doctor_Specialty_SpecialtyId] FOREIGN KEY ([SpecialtyId]) REFERENCES [Specialty] ([SpecialtyId]) ON DELETE CASCADE,
    CONSTRAINT [FK_Doctor_User_Id] FOREIGN KEY ([Id]) REFERENCES [User] ([Id])
);
GO

CREATE TABLE [Patient] (
    [PatientId] nvarchar(10) NOT NULL,
    [Id] int NULL,
    [FullName] nvarchar(50) NOT NULL,
    [Email] nvarchar(100) NOT NULL,
    [PhoneNumber] nvarchar(15) NOT NULL,
    [MedicalHistory] nvarchar(100) NOT NULL,
    [Gender] nvarchar(5) NOT NULL,
    [Address] nvarchar(100) NOT NULL,
    [DateOfBirth] date NOT NULL,
    [Allergies] nvarchar(100) NOT NULL,
    CONSTRAINT [PK_Patient] PRIMARY KEY ([PatientId]),
    CONSTRAINT [FK_Patient_User_Id] FOREIGN KEY ([Id]) REFERENCES [User] ([Id])
);
GO

CREATE TABLE [Receptionist] (
    [ReceptionistId] nvarchar(10) NOT NULL,
    [ReceptionistName] nvarchar(100) NOT NULL,
    [Id] int NULL,
    CONSTRAINT [PK_Receptionist] PRIMARY KEY ([ReceptionistId]),
    CONSTRAINT [FK_Receptionist_User_Id] FOREIGN KEY ([Id]) REFERENCES [User] ([Id])
);
GO

CREATE TABLE [SystemLog] (
    [LogId] nvarchar(10) NOT NULL,
    [Id] int NULL,
    [Content] nvarchar(1000) NOT NULL,
    [Timestamp] datetime2 NULL,
    CONSTRAINT [PK_SystemLog] PRIMARY KEY ([LogId]),
    CONSTRAINT [FK_SystemLog_User_Id] FOREIGN KEY ([Id]) REFERENCES [User] ([Id])
);
GO

CREATE TABLE [TimeSlot] (
    [TimeSlotId] nvarchar(10) NOT NULL,
    [DoctorId] nvarchar(10) NOT NULL,
    [StartTime] time NULL,
    [EndTime] time NULL,
    [MaxSlots] int NULL,
    [BookedSlots] int NULL,
    CONSTRAINT [PK_TimeSlot] PRIMARY KEY ([TimeSlotId]),
    CONSTRAINT [FK_TimeSlot_Doctor_DoctorId] FOREIGN KEY ([DoctorId]) REFERENCES [Doctor] ([DoctorId]) ON DELETE CASCADE
);
GO

CREATE TABLE [PatientRecord] (
    [RecordId] nvarchar(10) NOT NULL,
    [PatientId] nvarchar(10) NOT NULL,
    [CreatedDate] datetime2 NULL,
    [IsActive] bit NOT NULL,
    CONSTRAINT [PK_PatientRecord] PRIMARY KEY ([RecordId]),
    CONSTRAINT [FK_PatientRecord_Patient_PatientId] FOREIGN KEY ([PatientId]) REFERENCES [Patient] ([PatientId]) ON DELETE CASCADE
);
GO

CREATE TABLE [Appointment] (
    [AppointmentId] nvarchar(10) NOT NULL,
    [TimeSlotId] nvarchar(10) NOT NULL,
    [PatientId] nvarchar(10) NOT NULL,
    [StatusId] nvarchar(10) NOT NULL,
    CONSTRAINT [PK_Appointment] PRIMARY KEY ([AppointmentId]),
    CONSTRAINT [FK_Appointment_Patient_PatientId] FOREIGN KEY ([PatientId]) REFERENCES [Patient] ([PatientId]) ON DELETE CASCADE,
    CONSTRAINT [FK_Appointment_Status_StatusId] FOREIGN KEY ([StatusId]) REFERENCES [Status] ([StatusId]) ON DELETE CASCADE,
    CONSTRAINT [FK_Appointment_TimeSlot_TimeSlotId] FOREIGN KEY ([TimeSlotId]) REFERENCES [TimeSlot] ([TimeSlotId]) ON DELETE CASCADE
);
GO

CREATE TABLE [ExaminationForm] (
    [FormId] nvarchar(10) NOT NULL,
    [AppointmentId] nvarchar(10) NOT NULL,
    [Diagnosis] nvarchar(100) NOT NULL,
    [LabTestRequest] nvarchar(100) NOT NULL,
    [LabTestResult] nvarchar(100) NOT NULL,
    CONSTRAINT [PK_ExaminationForm] PRIMARY KEY ([FormId]),
    CONSTRAINT [FK_ExaminationForm_Appointment_AppointmentId] FOREIGN KEY ([AppointmentId]) REFERENCES [Appointment] ([AppointmentId]) ON DELETE CASCADE
);
GO

CREATE TABLE [Prescription] (
    [PrescriptionId] nvarchar(10) NOT NULL,
    [FormId] nvarchar(10) NOT NULL,
    [PrescribedDate] datetime2 NULL,
    CONSTRAINT [PK_Prescription] PRIMARY KEY ([PrescriptionId]),
    CONSTRAINT [FK_Prescription_ExaminationForm_FormId] FOREIGN KEY ([FormId]) REFERENCES [ExaminationForm] ([FormId]) ON DELETE CASCADE
);
GO

CREATE TABLE [PrescriptionDetail] (
    [PrescriptionId] nvarchar(10) NOT NULL,
    [MedicineId] nvarchar(10) NOT NULL,
    [Dosage] nvarchar(100) NOT NULL,
    [PrescribedQuantity] int NOT NULL,
    CONSTRAINT [PK_PrescriptionDetail] PRIMARY KEY ([PrescriptionId], [MedicineId]),
    CONSTRAINT [FK_PrescriptionDetail_Medicine_MedicineId] FOREIGN KEY ([MedicineId]) REFERENCES [Medicine] ([MedicineId]) ON DELETE CASCADE,
    CONSTRAINT [FK_PrescriptionDetail_Prescription_PrescriptionId] FOREIGN KEY ([PrescriptionId]) REFERENCES [Prescription] ([PrescriptionId]) ON DELETE CASCADE
);
GO

CREATE UNIQUE INDEX [IX_Admin_Id] ON [Admin] ([Id]) WHERE [Id] IS NOT NULL;
GO

CREATE INDEX [IX_Appointment_PatientId] ON [Appointment] ([PatientId]);
GO

CREATE INDEX [IX_Appointment_StatusId] ON [Appointment] ([StatusId]);
GO

CREATE INDEX [IX_Appointment_TimeSlotId] ON [Appointment] ([TimeSlotId]);
GO

CREATE UNIQUE INDEX [IX_Doctor_Id] ON [Doctor] ([Id]) WHERE [Id] IS NOT NULL;
GO

CREATE INDEX [IX_Doctor_SpecialtyId] ON [Doctor] ([SpecialtyId]);
GO

CREATE INDEX [IX_ExaminationForm_AppointmentId] ON [ExaminationForm] ([AppointmentId]);
GO

CREATE UNIQUE INDEX [IX_Patient_Id] ON [Patient] ([Id]) WHERE [Id] IS NOT NULL;
GO

CREATE INDEX [IX_PatientRecord_PatientId] ON [PatientRecord] ([PatientId]);
GO

CREATE INDEX [IX_Prescription_FormId] ON [Prescription] ([FormId]);
GO

CREATE INDEX [IX_PrescriptionDetail_MedicineId] ON [PrescriptionDetail] ([MedicineId]);
GO

CREATE UNIQUE INDEX [IX_Receptionist_Id] ON [Receptionist] ([Id]) WHERE [Id] IS NOT NULL;
GO

CREATE INDEX [IX_SystemLog_Id] ON [SystemLog] ([Id]);
GO

CREATE INDEX [IX_TimeSlot_DoctorId] ON [TimeSlot] ([DoctorId]);
GO

CREATE INDEX [IX_User_RoleId] ON [User] ([RoleId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260803104923_InitialCreate', N'8.0.29');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [Appointment] DROP CONSTRAINT [FK_Appointment_Patient_PatientId];
GO

ALTER TABLE [Appointment] DROP CONSTRAINT [FK_Appointment_Status_StatusId];
GO

ALTER TABLE [Appointment] DROP CONSTRAINT [FK_Appointment_TimeSlot_TimeSlotId];
GO

ALTER TABLE [Doctor] DROP CONSTRAINT [FK_Doctor_Specialty_SpecialtyId];
GO

ALTER TABLE [ExaminationForm] DROP CONSTRAINT [FK_ExaminationForm_Appointment_AppointmentId];
GO

ALTER TABLE [PatientRecord] DROP CONSTRAINT [FK_PatientRecord_Patient_PatientId];
GO

ALTER TABLE [Prescription] DROP CONSTRAINT [FK_Prescription_ExaminationForm_FormId];
GO

ALTER TABLE [TimeSlot] DROP CONSTRAINT [FK_TimeSlot_Doctor_DoctorId];
GO

ALTER TABLE [User] DROP CONSTRAINT [FK_User_Role_RoleId];
GO

DECLARE @var0 sysname;
SELECT @var0 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[User]') AND [c].[name] = N'RoleId');
IF @var0 IS NOT NULL EXEC(N'ALTER TABLE [User] DROP CONSTRAINT [' + @var0 + '];');
ALTER TABLE [User] ALTER COLUMN [RoleId] nvarchar(10) NULL;
GO

DECLARE @var1 sysname;
SELECT @var1 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[TimeSlot]') AND [c].[name] = N'DoctorId');
IF @var1 IS NOT NULL EXEC(N'ALTER TABLE [TimeSlot] DROP CONSTRAINT [' + @var1 + '];');
ALTER TABLE [TimeSlot] ALTER COLUMN [DoctorId] nvarchar(10) NULL;
GO

DECLARE @var2 sysname;
SELECT @var2 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[SystemLog]') AND [c].[name] = N'Content');
IF @var2 IS NOT NULL EXEC(N'ALTER TABLE [SystemLog] DROP CONSTRAINT [' + @var2 + '];');
ALTER TABLE [SystemLog] ALTER COLUMN [Content] nvarchar(1000) NULL;
GO

DECLARE @var3 sysname;
SELECT @var3 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Status]') AND [c].[name] = N'StatusName');
IF @var3 IS NOT NULL EXEC(N'ALTER TABLE [Status] DROP CONSTRAINT [' + @var3 + '];');
ALTER TABLE [Status] ALTER COLUMN [StatusName] nvarchar(100) NULL;
GO

DECLARE @var4 sysname;
SELECT @var4 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Role]') AND [c].[name] = N'RoleName');
IF @var4 IS NOT NULL EXEC(N'ALTER TABLE [Role] DROP CONSTRAINT [' + @var4 + '];');
ALTER TABLE [Role] ALTER COLUMN [RoleName] nvarchar(100) NULL;
GO

DECLARE @var5 sysname;
SELECT @var5 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Prescription]') AND [c].[name] = N'FormId');
IF @var5 IS NOT NULL EXEC(N'ALTER TABLE [Prescription] DROP CONSTRAINT [' + @var5 + '];');
ALTER TABLE [Prescription] ALTER COLUMN [FormId] nvarchar(10) NULL;
GO

DECLARE @var6 sysname;
SELECT @var6 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[PatientRecord]') AND [c].[name] = N'PatientId');
IF @var6 IS NOT NULL EXEC(N'ALTER TABLE [PatientRecord] DROP CONSTRAINT [' + @var6 + '];');
ALTER TABLE [PatientRecord] ALTER COLUMN [PatientId] nvarchar(10) NULL;
GO

DECLARE @var7 sysname;
SELECT @var7 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Patient]') AND [c].[name] = N'MedicalHistory');
IF @var7 IS NOT NULL EXEC(N'ALTER TABLE [Patient] DROP CONSTRAINT [' + @var7 + '];');
ALTER TABLE [Patient] ALTER COLUMN [MedicalHistory] nvarchar(100) NULL;
GO

DECLARE @var8 sysname;
SELECT @var8 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Patient]') AND [c].[name] = N'Allergies');
IF @var8 IS NOT NULL EXEC(N'ALTER TABLE [Patient] DROP CONSTRAINT [' + @var8 + '];');
ALTER TABLE [Patient] ALTER COLUMN [Allergies] nvarchar(100) NULL;
GO

DECLARE @var9 sysname;
SELECT @var9 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Medicine]') AND [c].[name] = N'MedicineName');
IF @var9 IS NOT NULL EXEC(N'ALTER TABLE [Medicine] DROP CONSTRAINT [' + @var9 + '];');
ALTER TABLE [Medicine] ALTER COLUMN [MedicineName] nvarchar(100) NULL;
GO

DECLARE @var10 sysname;
SELECT @var10 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ExaminationForm]') AND [c].[name] = N'LabTestResult');
IF @var10 IS NOT NULL EXEC(N'ALTER TABLE [ExaminationForm] DROP CONSTRAINT [' + @var10 + '];');
ALTER TABLE [ExaminationForm] ALTER COLUMN [LabTestResult] nvarchar(100) NULL;
GO

DECLARE @var11 sysname;
SELECT @var11 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ExaminationForm]') AND [c].[name] = N'LabTestRequest');
IF @var11 IS NOT NULL EXEC(N'ALTER TABLE [ExaminationForm] DROP CONSTRAINT [' + @var11 + '];');
ALTER TABLE [ExaminationForm] ALTER COLUMN [LabTestRequest] nvarchar(100) NULL;
GO

DECLARE @var12 sysname;
SELECT @var12 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ExaminationForm]') AND [c].[name] = N'AppointmentId');
IF @var12 IS NOT NULL EXEC(N'ALTER TABLE [ExaminationForm] DROP CONSTRAINT [' + @var12 + '];');
ALTER TABLE [ExaminationForm] ALTER COLUMN [AppointmentId] nvarchar(10) NULL;
GO

DECLARE @var13 sysname;
SELECT @var13 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Doctor]') AND [c].[name] = N'SpecialtyId');
IF @var13 IS NOT NULL EXEC(N'ALTER TABLE [Doctor] DROP CONSTRAINT [' + @var13 + '];');
ALTER TABLE [Doctor] ALTER COLUMN [SpecialtyId] nvarchar(10) NULL;
GO

DECLARE @var14 sysname;
SELECT @var14 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Doctor]') AND [c].[name] = N'DayOff');
IF @var14 IS NOT NULL EXEC(N'ALTER TABLE [Doctor] DROP CONSTRAINT [' + @var14 + '];');
ALTER TABLE [Doctor] ALTER COLUMN [DayOff] nvarchar(500) NULL;
GO

DECLARE @var15 sysname;
SELECT @var15 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Appointment]') AND [c].[name] = N'TimeSlotId');
IF @var15 IS NOT NULL EXEC(N'ALTER TABLE [Appointment] DROP CONSTRAINT [' + @var15 + '];');
ALTER TABLE [Appointment] ALTER COLUMN [TimeSlotId] nvarchar(10) NULL;
GO

DECLARE @var16 sysname;
SELECT @var16 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Appointment]') AND [c].[name] = N'StatusId');
IF @var16 IS NOT NULL EXEC(N'ALTER TABLE [Appointment] DROP CONSTRAINT [' + @var16 + '];');
ALTER TABLE [Appointment] ALTER COLUMN [StatusId] nvarchar(10) NULL;
GO

DECLARE @var17 sysname;
SELECT @var17 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Appointment]') AND [c].[name] = N'PatientId');
IF @var17 IS NOT NULL EXEC(N'ALTER TABLE [Appointment] DROP CONSTRAINT [' + @var17 + '];');
ALTER TABLE [Appointment] ALTER COLUMN [PatientId] nvarchar(10) NULL;
GO

CREATE UNIQUE INDEX [IX_Patient_Email] ON [Patient] ([Email]);
GO

ALTER TABLE [Appointment] ADD CONSTRAINT [FK_Appointment_Patient_PatientId] FOREIGN KEY ([PatientId]) REFERENCES [Patient] ([PatientId]);
GO

ALTER TABLE [Appointment] ADD CONSTRAINT [FK_Appointment_Status_StatusId] FOREIGN KEY ([StatusId]) REFERENCES [Status] ([StatusId]);
GO

ALTER TABLE [Appointment] ADD CONSTRAINT [FK_Appointment_TimeSlot_TimeSlotId] FOREIGN KEY ([TimeSlotId]) REFERENCES [TimeSlot] ([TimeSlotId]);
GO

ALTER TABLE [Doctor] ADD CONSTRAINT [FK_Doctor_Specialty_SpecialtyId] FOREIGN KEY ([SpecialtyId]) REFERENCES [Specialty] ([SpecialtyId]);
GO

ALTER TABLE [ExaminationForm] ADD CONSTRAINT [FK_ExaminationForm_Appointment_AppointmentId] FOREIGN KEY ([AppointmentId]) REFERENCES [Appointment] ([AppointmentId]);
GO

ALTER TABLE [PatientRecord] ADD CONSTRAINT [FK_PatientRecord_Patient_PatientId] FOREIGN KEY ([PatientId]) REFERENCES [Patient] ([PatientId]);
GO

ALTER TABLE [Prescription] ADD CONSTRAINT [FK_Prescription_ExaminationForm_FormId] FOREIGN KEY ([FormId]) REFERENCES [ExaminationForm] ([FormId]);
GO

ALTER TABLE [TimeSlot] ADD CONSTRAINT [FK_TimeSlot_Doctor_DoctorId] FOREIGN KEY ([DoctorId]) REFERENCES [Doctor] ([DoctorId]);
GO

ALTER TABLE [User] ADD CONSTRAINT [FK_User_Role_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [Role] ([RoleId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260805022602_AddUniqueToEmail', N'8.0.29');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [TimeSlot] ADD [Date] date NOT NULL DEFAULT '0001-01-01';
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260806141924_DateToTableTimeSlot', N'8.0.29');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE UNIQUE INDEX [IX_Patient_PhoneNumber] ON [Patient] ([PhoneNumber]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260818063914_AddUniqueToPhoneNumber', N'8.0.29');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [Appointment] ADD [IsReminded] bit NOT NULL DEFAULT CAST(0 AS bit);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260827040319_AddIsRemindedToAppointment', N'8.0.29');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [Doctor] ADD [Email] nvarchar(100) NOT NULL DEFAULT N'';
GO

CREATE UNIQUE INDEX [IX_Doctor_Email] ON [Doctor] ([Email]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260830053746_AddEmailToDoctor', N'8.0.29');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [Receptionist] ADD [Email] nvarchar(100) NOT NULL DEFAULT N'';
GO

ALTER TABLE [Admin] ADD [Email] nvarchar(100) NOT NULL DEFAULT N'';
GO

CREATE UNIQUE INDEX [IX_Receptionist_Email] ON [Receptionist] ([Email]);
GO

CREATE UNIQUE INDEX [IX_Admin_Email] ON [Admin] ([Email]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260830054029_AddEmailToAdminAndReceptionist', N'8.0.29');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [Appointment] ADD [IsConfirmEmailSent] bit NOT NULL DEFAULT CAST(0 AS bit);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260901091511_AddIsConfirmEmailSentToAppointment', N'8.0.29');
GO

COMMIT;
GO

