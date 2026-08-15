# 🏥 Hệ thống đặt lịch khám và quản lý phòng khám (Clinic Appointment & Patient Management System)

Các phòng khám tư và cơ sở y tế nhỏ thường đặt lịch qua điện thoại hoặc sổ giấy, dễ trùng giờ và quá tải khung giờ cao điểm. Bệnh nhân quên lịch dẫn đến tỷ lệ bỏ hẹn cao, gây lãng phí thời gian bác sĩ. Hồ sơ khám và đơn thuốc rời rạc, khó tra cứu khi tái khám. Đề tài xây dựng hệ thống đặt lịch khám và quản lý phòng khám: đặt lịch chống trùng.

---

## 🛠️ Công nghệ sử dụng

* **Frontend:** ReactJS
* **Backend:** C#, ASP.NET Core 8
* **Database:** SQL Server
* **Background Jobs:** BullMQ

---

## ✨ Tính năng chính

* **Cho phép bệnh nhân đặt lịch khám trực tuyến theo bác sĩ và khung giờ, chống trùng lịch**
* **Quản lý hồ sơ bệnh nhân, phiếu khám, chỉ định và đơn thuốc**
* **Hệ thống có tính năng đăng nhập và phân quyền vai trò**

---

### 🚀 Hướng dẫn cài đặt và chạy Backend

**Bước 1: Clone mã nguồn từ GitHub**
```bash
git clone [https://github.com/lehuy0210/clinic-appointment-patient-management-system.git](https://github.com/lehuy0210/clinic-appointment-patient-management-system.git)
```

**Bước 2: Cấu hình chuỗi kết nối (Connection String) và Key của JWT**
- Mở file `appsettings.Example.json` và cập nhật thông tin `ConnectionStrings` cho phù hợp với cấu hình SQL Server trên máy của bạn. Cập nhật `Key` của JWT để đảm bảo bảo mật.

**Bước 3: Khởi tạo Database (Migration & Seed Data)**
1. Mở dự án bằng **Visual Studio**.
2. Mở **Package Manager Console** (Vào menu `Tools` > `NuGet Package Manager` > `Package Manager Console`).
3. Chạy lệnh sau để tự động khởi tạo Database:
   ```powershell
   Update-Database
   ```
   *(💡 Mẹo: Hoặc bạn có thể chạy trực tiếp file `Schema.sql`)*
4. Mở **SQL Server Management Studio** (hoặc công cụ quản trị CSDL tương đương), chạy các script sau để tạo View, Stored Procedure, Function và dữ liệu mẫu:
   - Chạy file `T-SQL.sql`
   - Chạy file `SeedData.sql`

**Bước 4: Cấu hình và khởi chạy Worker (BullMQ)**
- Mở thư mục `clinic-worker` và cấu hình Port của Redis, Database, API xử lý nội bộ trong file `.env.example`.
- Mở `appsettings.Example.json` trong Backend để cấu hình `InternalNodeUrl` theo Port API xử lý nội bộ bên Worker
- Mở Terminal tại thư mục `docker` (nơi chứa file `compose.yaml`).
- Chạy lệnh sau để khởi chạy container ở chế độ background:
  ```bash
  docker compose up -d
  ```

**Bước 5: Chạy Test Case**
- Mở **Test Explorer** trong Visual Studio và chạy toàn bộ Test Case để kiểm tra, đảm bảo các module hoạt động chính xác.

**Bước 6: Khởi chạy dự án**
- Nhấn `F5` trên Visual Studio để chạy.
- **Hoặc** sử dụng Package Manager Console / Terminal, trỏ vào thư mục project `Api` và chạy lệnh:
  ```bash
  dotnet run
  ```

---

### 🔑 Danh sách tài khoản Demo

| Vai trò | Tài khoản | Mật khẩu |
| :--- | :--- | :--- |
| **Bệnh nhân** | `nguyenvana` | `123456` |
| **Quản trị viên** | `admin` | `123456` |
| **Bác sĩ** | `doctor` | `123456` |
| **Lễ tân** | `letan` | `123456` |
