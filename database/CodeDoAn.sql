USE ClinicSystem
GO
CREATE PROC sp_DangKyTaiKhoan
(
	@TenDangNhap nvarchar(100),
	@MatKhau nvarchar(100),
	@MaVaiTro nvarchar(10),
	@KichHoat bit
)
AS
BEGIN
	INSERT INTO NguoiDung(TenDangNhap,MatKhau,MaVaiTro,KichHoat)
	VALUES(@TenDangNhap,@MatKhau,@MaVaiTro,@KichHoat)
END
GO

CREATE PROC sp_TaoVaiTro
(
	@MaVaiTro nvarchar(10),
	@TenVaiTro nvarchar(100)
)
AS
BEGIN
	INSERT INTO VaiTro(MaVaiTro,TenVaiTro)
	VALUES(@MaVaiTro, @TenVaiTro)
END
GO

EXEC sp_TaoVaiTro N'VT-01',N'Quản trị'
GO
EXEC sp_TaoVaiTro N'VT-02',N'Bác sĩ'
GO
EXEC sp_TaoVaiTro N'VT-03',N'Lễ tân'
GO
EXEC sp_TaoVaiTro N'VT-04',N'Bệnh nhân'

EXEC sp_DangKyTaiKhoan N'admin',N'admin',N'VT-01',1

ALTER PROC sp_LayThongTinNguoiDung
(
	@TenDangNhap nvarchar(100)
)
AS
BEGIN
	SELECT Id, TenDangNhap, MatKhau, MaVaiTro,KichHoat
	FROM NguoiDung
	WHERE TenDangNhap = @TenDangNhap
END

ALTER TABLE BenhNhan
ALTER COLUMN Email nvarchar(100) not null

CREATE PROC sp_CapNhatThongTinHoSo
(
	@MaBenhNhan nvarchar(10),
	@Id int,
	@HoTen nvarchar(50),
	@SoDienThoai nvarchar(15),
	@TienSuBenh nvarchar(100),
	@GioiTinh nvarchar(5),
	@DiaChi nvarchar(100),
	@NgaySinh date,
	@DiUng nvarchar(100),
	@Email nvarchar(100)
)
AS
BEGIN
	IF EXISTS (SELECT 1 FROM BenhNhan WHERE Id = @Id)
	BEGIN
		UPDATE BenhNhan
		SET HoTen = @HoTen,
			SoDienThoai = @SoDienThoai,
			TienSuBenh = @TienSuBenh,
			GioiTinh = @GioiTinh,
			DiaChi = @DiaChi,
			NgaySinh = @NgaySinh,
			DiUng = @DiUng,
			Email = @Email
		WHERE Id = @Id
	END
	ELSE
	BEGIN
	INSERT INTO BenhNhan(MaBenhNhan,Id,HoTen,SoDienThoai,TienSuBenh,GioiTinh,DiaChi,NgaySinh,DiUng,Email)
	VALUES(@MaBenhNhan,@Id,@HoTen,@SoDienThoai,@TienSuBenh,@GioiTinh,@DiaChi,@NgaySinh,@DiUng,@Email)
	END
END

CREATE VIEW DanhSachHoSoBenhNhan
AS
SELECT * FROM HoSoBenhNhan
WHERE MaBenhNhan = @MaBenhNhan

CREATE FUNCTION dbo.fn_DanhSachHoSoBenhNhan (@MaBenhNhan NVARCHAR(10))
RETURNS TABLE
AS
RETURN
(
SELECT * FROM HoSoBenhNhan
WHERE MaBenhNhan = @MaBenhNhan
);

ALTER PROC sp_LapHoSoKham
(
	@MaHoSo nvarchar(10),
	@MaBenhNhan nvarchar(10),
	@KichHoat bit
)
AS
BEGIN
IF EXISTS (SELECT 1 FROM HoSoBenhNhan WHERE MaHoSo = @MaHoSo)
	BEGIN
        RAISERROR(N'Hồ sơ khám này đã được lập từ trước!', 16, 1);
        RETURN;
	END

        INSERT INTO HoSoBenhNhan(MaHoSo, MaBenhNhan, NgayLap) 
        VALUES(@MaHoSo, @MaBenhNhan,GETDATE())

		UPDATE HoSoBenhNhan
		SET KichHoat = @KichHoat
		WHERE MaHoSo = @MaHoSo
END

ALTER TABLE HoSoBenhNhan
ADD KichHoat bit default 0 

EXEC sp_LapHoSoKham N'HS-2', N'BN-2', 1;

CREATE PROC sp_CapNhatMatKhau
(
	@Id int,
	@MatKhau nvarchar(100)
)
AS
BEGIN
	UPDATE NguoiDung
	SET MatKhau = @MatKhau
	WHERE Id = @Id
END

ALTER PROC sp_XoaTaiKhoan
(
	@Id int,
	@KichHoat bit
)
AS
BEGIN
	BEGIN TRAN;

	UPDATE NguoiDung
	SET KichHoat = @KichHoat
	WHERE Id = @Id

	UPDATE HoSoBenhNhan
	SET KichHoat = @KichHoat
	WHERE MaBenhNhan IN (
            SELECT MaBenhNhan 
            FROM BenhNhan 
            WHERE Id = @Id
        );

	COMMIT TRAN;
END

UPDATE HoSoBenhNhan
SET KichHoat = 1
WHERE MaHoSo = N'HS-2'