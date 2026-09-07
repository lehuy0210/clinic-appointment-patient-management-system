# 🏥 Hệ thống Đặt lịch khám và Quản lý phòng khám

_(Clinic Appointment & Patient Management System)_

---

## 🛠️ Công nghệ sử dụng

- **Frontend:** ReactJS (Vite)
- **Backend:** C#, ASP.NET Core 8
- **Database:** SQL Server
- **Background Jobs:** BullMQ (Redis)

---

## 🏷️ Phiên bản công nghệ

- NodeJS: v22.13.0
- ReactJS: v19.2.8
- ASP.NET Core: v8.0

## ✨ Tính năng chính

- Cho phép bệnh nhân đặt lịch khám trực tuyến theo bác sĩ và khung giờ, chống trùng lịch
- Quản lý hồ sơ bệnh nhân, phiếu khám, chỉ định và đơn thuốc
- Hệ thống có tính năng đăng nhập và phân quyền vai trò

---

## 🚀 Chạy nhanh

**Bước 1: Clone mã nguồn**

```bash
git clone [https://github.com/lehuy0210/clinic-appointment-patient-management-system.git](https://github.com/lehuy0210/clinic-appointment-patient-management-system.git)
```

**Bước 2: Cấu hình hệ thống**

- Cấu hình appsettings.Example.json ở backend(clinic-backend/API)
- Cấu hình .env.example ở Frontend(clinic-frontend)
- Cấu hình .env.example ở Worker(clinic-worker)

**Bước 3: Chạy các file database**

- Chạy file `Schema.sql`,`T-SQL`,`SeedData`

**Bước 4: Chạy docker**

- Vào thư mục docker
- Chạy lệnh `bash docker compose up -d --build` trong terminal (Nhớ phải bật Docker Desktop)

## 🚀 Hướng dẫn cài đặt và khởi chạy

Để chạy dự án trên máy cá nhân, hãy đảm bảo bạn đã cài đặt **.NET 8 SDK**, **Node.js**, **SQL Server** và **Docker** (để chạy Redis/BullMQ).

### 🖥️ 1. Cài đặt và khởi chạy Backend (ASP.NET Core)

**Bước 1: Clone mã nguồn**

```bash
git clone [https://github.com/lehuy0210/clinic-appointment-patient-management-system.git](https://github.com/lehuy0210/clinic-appointment-patient-management-system.git)
```

**Bước 2: Cấu hình hệ thống**

- Mở file `appsettings.Example.json` đổi tên thành `appsettings.json`.
- Cập nhật `ConnectionStrings` cho phù hợp với SQL Server của bạn.
- Cập nhật `Key` của JWT để đảm bảo bảo mật.
- Cấu hình `InternalNodeUrl` theo Port API nội bộ của Worker và thiết lập `AllowedOrigins` (CORS) cho Frontend.

**Bước 3: Khởi tạo Database (Migration & Seed Data)**

1. Mở dự án bằng **Visual Studio**.
2. Mở **Package Manager Console** (`Tools` > `NuGet Package Manager`).
3. Chạy lệnh tự động khởi tạo Database:
   ```powershell
   Update-Database
   ```
   _(💡 Mẹo: Hoặc bạn có thể chạy trực tiếp file `Schema.sql`)_
4. Mở **SQL Server Management Studio** và chạy lần lượt các script sau để tạo View, Stored Procedure và dữ liệu mẫu:
   - Chạy file `T-SQL.sql`
   - Chạy file `SeedData.sql`

**Bước 4: Cấu hình và khởi chạy Worker (BullMQ)**

- Mở thư mục `clinic-worker`, sửa `.env.example` thành `.env` và cấu hình Port Redis, Database, API xử lý nội bộ.
- Mở Terminal tại thư mục `docker` (nơi chứa `compose.yaml`), chạy container:
  ```bash
  docker compose up -d
  ```
- Mở Terminal mới, di chuyển vào thư mục `clinic-worker` và khởi chạy Worker:
  ```bash
  cd clinic-worker
  npm install
  node worker.js
  ```

**Bước 5: Chạy Test Case**

- Mở project **ApiTest** trong Visual Studio và chạy toàn bộ Test Case để đảm bảo các module hoạt động chính xác.

**Bước 6: Khởi chạy API**

- Nhấn `F5` trên Visual Studio, hoặc mở Terminal tại thư mục `Api` và chạy:
  ```bash
  dotnet run
  ```

---

### 🌐 2. Cài đặt và khởi chạy Frontend (ReactJS)

**Bước 1: Cấu hình môi trường**

- Di chuyển vào thư mục Frontend.
- Đổi tên file `.env.example` thành `.env`.
- Cấu hình IP của `VITE_API_URL` sao cho khớp với địa chỉ Backend đang chạy (để tránh lỗi CORS).

**Bước 2: Cài đặt thư viện và Khởi chạy**

- Mở Terminal tại thư mục Frontend và chạy lệnh:
  ```bash
  npm install
  npm run dev
  ```

---

## 🔑 Danh sách tài khoản Demo

Sử dụng các tài khoản dưới đây để trải nghiệm các tính năng theo từng vai trò:

| Vai trò           | Tài khoản    | Mật khẩu |
| :---------------- | :----------- | :------- |
| **Bệnh nhân**     | `nguyenvana` | `123456` |
| **Quản trị viên** | `admin`      | `123456` |
| **Bác sĩ**        | `doctor`     | `123456` |
| **Lễ tân**        | `letan`      | `123456` |
