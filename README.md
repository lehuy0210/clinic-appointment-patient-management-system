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

### 🚀 Hướng dẫn chạy Backend

**Bước 1: Clone mã nguồn từ GitHub**
```bash
git clone https://github.com/lehuy0210/clinic-appointment-patient-management-system.git
```
**Bước 2: Cập nhật Database**
- Mở Visual Studio, vào menu **Tools** > **NuGet Package Manager** > **Package Manager Console**.
- Tại mục **Default project**, chọn: `Data`.
- Chạy lệnh sau để tạo database:
```powershell
Update-Database
```

**Bước 3: Khởi tạo Schema và Dữ liệu mẫu**
- Sử dụng SQL Server Management Studio.
- Mở thư mục `Database` trong source code và thực thi (Execute) lần lượt 2 file script sau:
  1. `Schema.sql`
  2. `SeedData.sql`
