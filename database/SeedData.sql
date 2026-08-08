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