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

### Hướng dẫn chạy Backend

**B1:** Clone url github
`git clone <url-github>`

**B2:** Cập nhật Database
Mở **Package Manager Console** -> chọn default project: **Data** -> chạy lệnh:
`Update-Database`

**B3:** Khởi tạo dữ liệu
Chạy script **Schema** và **SeedData** trong thư mục **Database**.
