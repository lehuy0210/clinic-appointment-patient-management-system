# 🏥 Hệ thống đặt lịch khám và quản lý phòng khám (Clinic Appointment & Patient Management System)

Các phòng khám tư và cơ sở y tế nhỏ thường đặt lịch qua điện thoại hoặc sổ giấy, dễ trùng giờ và quá tải khung giờ cao điểm. Bệnh nhân quên lịch dẫn đến tỷ lệ bỏ hẹn cao, gây lãng phí thời gian bác sĩ. Hồ sơ khám và đơn thuốc rời rạc, khó tra cứu khi tái khám. Đề tài xây dựng hệ thống đặt lịch khám và quản lý phòng khám: đặt lịch chống trùng.

## 🛠️ Công nghệ sử dụng

* **Frontend:** ReactJS
* **Backend:** C#, ASP.NET Core 8
* **Database:** SQL Server
* **Background Jobs:** BullMQ

## ✨ Tính năng chính

* **Cho phép bệnh nhân đặt lịch khám trực tuyến theo bác sĩ và khung giờ, chống trùng lịch**
* **Quản lý hồ sơ bệnh nhân, phiếu khám, chỉ định và đơn thuốc**
* **Hệ thống có tính năng đăng nhập và phân quyền vai trò**

### 🚀 Hướng dẫn cài đặt và chạy Backend

**Bước 1: Clone mã nguồn từ GitHub**
```bash
git clone https://github.com/lehuy0210/clinic-appointment-patient-management-system.git
```

**Bước 2: Cấu hình chuỗi kết nối (Connection String) và Key của JWT**
- Mở file `appsettings.Example.json` và sửa lại thông tin kết nối (`ConnectionStrings`) cho phù hợp với cấu hình SQL Server trên máy của bạn.
- Sửa `Key` của JWT trong `appsettings.Example.json`

**Bước 3: Chạy migration**
- Mở **Visual Studio**.
- Mở **Package Manager Console** (Vào menu `Tools` > `NuGet Package Manager` > `Package Manager Console`).
- Gõ và chạy lệnh sau để tự động tạo Database:
```powershell
Update-Database
```
**Bước 4: Chạy T-SQL chứa View,Stored Procedure, Function và Dữ liệu mẫu (Seed data)**
- ``T-SQL.sql``
- ``SeedData.sql``

**Bước 5: Chạy dự án**
- Nhấn `F5` trên Visual Studio để chạy.
- Hoặc sử dụng **Package Manager Console**, đổi default project ``Api`` và chạy lệnh:
```bash
dotnet run
```

