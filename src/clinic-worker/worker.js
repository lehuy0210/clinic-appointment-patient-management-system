// Tất cả do AI sinh ra
require("dotenv").config({ override: true });
const express = require("express");
const sql = require("mssql");
const bcrypt = require("bcrypt");
const winston = require("winston");
const nodemailer = require("nodemailer");
const dns = require("dns");
dns.setDefaultResultOrder("ipv4first");

const logger = winston.createLogger({
  level: process.env.LOG_LEVEL || "debug",
  format: winston.format.combine(
    winston.format.timestamp({ format: "DD-MM-YYYY HH:mm:ss" }),
    winston.format.printf(({ timestamp, level, message }) => {
      return `[${timestamp}] [${level.toUpperCase()}] ${message}`;
    }),
  ),
  transports: [new winston.transports.Console()],
});

process.on("uncaughtException", (err) => {
  logger.error(`[CRITICAL] Lỗi không lường trước (Uncaught Exception): ${err.message}`, err);
  process.exit(1);
});

process.on("unhandledRejection", (reason, promise) => {
  logger.error(`[CRITICAL] Lỗi Promise không được bắt (Unhandled Rejection):`, reason, promise);
  process.exit(1);
});

const dbConfig = {
  server: process.env.DB_SERVER,
  database: process.env.DB_NAME,
  user: process.env.DB_USER,
  password: process.env.DB_PASSWORD,
  port: parseInt(process.env.DB_PORT) || 1433,
  requestTimeout: 30000,
  connectionTimeout: 15000,
  options: {
    encrypt: process.env.DB_ENCRYPT === "true",
    trustServerCertificate: true,
  },
};

if (process.env.DB_INSTANCE) {
  dbConfig.options.instanceName = process.env.DB_INSTANCE;
}

const poolPromise = new sql.ConnectionPool(dbConfig)
  .connect()
  .then(async (pool) => {
    logger.info("✅ Đã kết nối thành công tới SQL Server");

    pool.on('error', err => {
      logger.error(`❌ Mất kết nối DB đột ngột trong quá trình chạy: ${err.message}`);
      process.exit(1);
    });

    const checkDb = await pool.request().query("SELECT @@SERVERNAME AS Srv, DB_NAME() AS Db");
    logger.info(`===> WORKER ĐANG KẾT NỐI VÀO: Server=${checkDb.recordset[0].Srv}, DB=${checkDb.recordset[0].Db}, Port=${dbConfig.port}`);

    return pool;
  })
  .catch((err) => {
    logger.error(`❌ Lỗi kết nối SQL Server lúc khởi động: ${err.message}`);
    process.exit(1);
  });

const app = express();
app.use(express.json());
app.get("/api/keep-alive", (_req, res) => res.status(200).send("OK"));

app.post("/api/internal/enqueue", async (req, res) => {
  try {
    const { JobId, Data } = req.body;
    const resolvedId = Data.id !== undefined ? Data.id : Data.Id;

    const appointmentId = Data.appointmentId || Data.AppointmentId || null;
    const timeSlotId = (Data.timeSlotId || Data.TimeSlotId || "").replace(/[^a-zA-Z0-9-]/g, "");
    const statusId = Data.statusId || Data.StatusId || "S-01";
    const medicalHistory = Data.medicalHistory || Data.MedicalHistory || null;
    const fullName = Data.fullName || Data.FullName || null;
    const phoneNumber = Data.phoneNumber || Data.PhoneNumber || null;
    const email = Data.email || Data.Email || null;
    const gender = Data.gender || Data.Gender || null;
    const dateOfBirth = Data.dateOfBirth || Data.DateOfBirth || null;
    const address = Data.address || Data.Address || null;

    logger.info(`[Booking] ⏳ Xử lý trực tiếp Job ID: ${JobId || "N/A"}`);

    const pool = await poolPromise;
    const request = pool.request();

    let guestPasswordHash = null;
    if (!resolvedId && phoneNumber) {
      const saltRounds = 10;
      guestPasswordHash = await bcrypt.hash(phoneNumber, saltRounds);
    }

    let parsedDateOfBirth = null;
    if (dateOfBirth && typeof dateOfBirth === "string" && dateOfBirth.trim() !== "") {
      const d = new Date(dateOfBirth);
      if (!isNaN(d.getTime())) {
        parsedDateOfBirth = d;
      }
    }

    request.input("AppointmentId", sql.NVarChar(10), appointmentId);
    request.input("Id", sql.Int, resolvedId || null);
    request.input("FullName", sql.NVarChar(50), fullName || null);
    request.input("PhoneNumber", sql.NVarChar(15), phoneNumber || null);
    request.input("Email", sql.NVarChar(100), email || null);
    request.input("Gender", sql.NVarChar(10), gender || null);
    request.input("DateOfBirth", sql.Date, parsedDateOfBirth);
    request.input("Address", sql.NVarChar(100), address || null);
    request.input("TimeSlotId", sql.NVarChar(10), timeSlotId);
    request.input("StatusId", sql.NVarChar(10), statusId);
    request.input("MedicalHistory", sql.NVarChar(100), medicalHistory || null);
    request.input("GuestPasswordHash", sql.NVarChar(100), guestPasswordHash);

    const dbResult = await request.execute("sp_BookingAppointment");

    let dbGeneratedId = null;
    if (dbResult.recordsets && dbResult.recordsets[0] && dbResult.recordsets[0][0]) {
      dbGeneratedId = dbResult.recordsets[0][0].AppointmentId;
    } else if (dbResult.recordset && dbResult.recordset[0]) {
      dbGeneratedId = dbResult.recordset[0].AppointmentId;
    }

    const finalAppointmentId = dbGeneratedId || appointmentId;

    if (!finalAppointmentId) {
      throw new Error("Không thể xác định hoặc tạo mã lịch hẹn từ cơ sở dữ liệu.");
    }

    logger.info(`[Booking] ✅ Đặt lịch thành công với mã chuẩn xác: ${finalAppointmentId}`);
    return res.status(200).json({ success: true, appointmentId: finalAppointmentId });

  } catch (error) {
    logger.error(`[Booking] ❌ LỖI ĐẶT LỊCH: ${error.message}`);
    return res.status(409).json({
      success: false,
      message: error.message,
    });
  }
});

const PORT = process.env.PORT || 4000;
app.listen(PORT, () => {
  logger.info(`🛡️ API nội bộ đang chạy tại port ${PORT}`);
});

const transporter = nodemailer.createTransport({
  host: process.env.SMTP_HOST,
  port: process.env.SMTP_PORT,
  secure: false,
  connectionTimeout: 10000,
  greetingTimeout: 5000,
  socketTimeout: 20000,
  auth: {
    user: process.env.SMTP_USER,
    pass: process.env.SMTP_PASS,
  },
  family: 4
});

let isAutoConfirmRunning = false;
setInterval(async () => {
  if (isAutoConfirmRunning) {
    logger.warn(`[Auto_Confirm] ⚠️ Bỏ qua chu kỳ này vì chu kỳ trước chưa chạy xong (chống kẹt RAM)`);
    return;
  }
  isAutoConfirmRunning = true;

  try {
    logger.info(`[Auto_Confirm] ⏰ Đang quét CSDL kiểm tra lịch hẹn chờ xác nhận...`);

    const pool = await poolPromise;
    const request = pool.request();

    const dbResult = await request.execute("sp_ProcessUnsentConfirmations");
    const unsentList = dbResult.recordset || [];

    if (unsentList.length > 0) {
      logger.info(`[Auto_Confirm] 🔎 Tìm thấy ${unsentList.length} lịch hẹn mới xác nhận (S-02). Đang gửi mail...`);
    } else {
      logger.debug(`[Auto_Confirm] ℹ️ Không có lịch hẹn mới nào cần gửi mail xác nhận.`); // Giảm xuống debug để đỡ rác log
    }

    for (const appt of unsentList) {
      const d = new Date(appt.AppointmentDate);
      const dateStr = `${String(d.getDate()).padStart(2, "0")}/${String(d.getMonth() + 1).padStart(2, "0")}/${d.getFullYear()}`;
      let timeStr = appt.StartTime;
      if (timeStr instanceof Date) timeStr = timeStr.toISOString().substring(11, 16);
      else if (typeof timeStr === "string") timeStr = timeStr.substring(0, 5);

      if (appt.Email) {
        try {
          await transporter.sendMail({
            from: `"Phòng Khám Đa Khoa" <${process.env.SMTP_USER}>`,
            to: appt.Email,
            subject: "Xác nhận thành công lịch hẹn khám bệnh",
            text: `Xin chào ${appt.PatientName},\n\nLịch hẹn khám bệnh của bạn (Mã lịch: ${appt.AppointmentId}) vào lúc ${timeStr} ngày ${dateStr} với bác sĩ ${appt.DoctorName} đã được phòng khám xác nhận thành công.\n\nVui lòng đến đúng giờ nhé.\n\nTrân trọng!`,
          });
          logger.info(`[Auto_Confirm] ✅ Đã gửi email xác nhận tới Bệnh nhân: ${appt.Email}`);
        } catch (err) {
          logger.error(`[Auto_Confirm] ❌ Lỗi mail BN ${appt.Email}: ${err.message}`);
        }
      }

      if (appt.DoctorEmail) {
        try {
          await transporter.sendMail({
            from: `"Hệ thống Phòng Khám" <${process.env.SMTP_USER}>`,
            to: appt.DoctorEmail,
            subject: `Lịch hẹn mới đã xác nhận: ${appt.PatientName}`,
            text: `Chào bác sĩ ${appt.DoctorName},\n\nHệ thống thông báo có lịch hẹn mới đã được xác nhận:\n- Bệnh nhân: ${appt.PatientName}\n- Thời gian: ${timeStr} ngày ${dateStr}\n- Mã lịch: ${appt.AppointmentId}\n\nTrân trọng.`,
          });
          logger.info(`[Auto_Confirm] ✅ Đã gửi email thông báo tới Bác sĩ: ${appt.DoctorEmail}`);
        } catch (err) {
          logger.error(`[Auto_Confirm] ❌ Lỗi mail BS ${appt.DoctorEmail}: ${err.message}`);
        }
      }
    }
  } catch (err) {
    logger.error(`[Auto_Confirm] ❌ Lỗi quét mail xác nhận: ${err.message}`);
  } finally {
    isAutoConfirmRunning = false;
  }
}, 60000);


let isReminderRunning = false;
setInterval(async () => {
  if (isReminderRunning) {
    logger.warn(`[QT-5] ⚠️ Bỏ qua chu kỳ này vì chu kỳ trước chưa chạy xong`);
    return;
  }
  isReminderRunning = true;

  logger.info(`[QT-5] 🔄 Đang quét CSDL để kiểm tra lịch quá hạn và nhắc hẹn...`);
  try {
    const pool = await poolPromise;
    const request = pool.request();

    const dbResult = await request.execute("sp_ProcessRemindersAndNoShows");
    const expiredHolds = dbResult.recordsets[0] || [];
    const noShows = dbResult.recordsets[1] || [];
    const reminders = dbResult.recordsets[2] || [];

    if (expiredHolds.length > 0 || noShows.length > 0 || reminders.length > 0) {
      logger.info(
        `[QT-5] 📊 Thống kê: Hủy ${expiredHolds.length} giữ tạm | Bỏ hẹn ${noShows.length} | Gửi ${reminders.length} nhắc lịch.`,
      );
    } else {
      logger.debug(`[QT-5] ℹ️ Không có lịch hẹn quá hạn hoặc lịch cần nhắc nhở trong chu kỳ này.`); // Giảm xuống debug
    }

    for (const item of expiredHolds) {
      const d = new Date(item.AppointmentDate);
      const dateStr = `${String(d.getDate()).padStart(2, "0")}/${String(d.getMonth() + 1).padStart(2, "0")}/${d.getFullYear()}`;
      let timeStr = item.StartTime;
      if (timeStr instanceof Date) timeStr = timeStr.toISOString().substring(11, 16);
      else if (typeof timeStr === "string") timeStr = timeStr.substring(0, 5);

      if (item.Email) {
        try {
          await transporter.sendMail({
            from: `"Phòng Khám Đa Khoa" <${process.env.SMTP_USER}>`,
            to: item.Email,
            subject: "Thông báo: Hủy lịch hẹn do quá hạn xác nhận",
            text: `Xin chào ${item.PatientName},\n\nDo phòng khám không thể xác nhận lịch hẹn của bạn (dự kiến vào ${dateStr} lúc ${timeStr}) trong thời gian quy định, hệ thống đã tự động hủy lịch giữ tạm để nhường chỗ cho bệnh nhân khác.\n\nVui lòng đặt lại lịch mới nếu bạn vẫn có nhu cầu đến khám.\n\nTrân trọng!`,
          });
        } catch (err) {
          logger.error(`❌ Lỗi gửi email tới ${item.Email}: ${err.message}`);
        }
      }
      if (item.DoctorEmail) {
        try {
          await transporter.sendMail({
            from: `"Hệ thống Phòng Khám" <${process.env.SMTP_USER}>`,
            to: item.DoctorEmail,
            subject: `Hệ thống: Hủy lịch khám của bệnh nhân ${item.PatientName}`,
            text: `Chào bác sĩ ${item.DoctorName},\n\nBệnh nhân ${item.PatientName} (Mã lịch: ${item.AppointmentId}) có lịch hẹn khám vào ngày ${dateStr} lúc ${timeStr} nhưng đã quá hạn xác nhận. Hệ thống đã tự động giải phóng ca khám này.\n\nTrân trọng.`,
          });
        } catch (err) {
          logger.error(`❌ Lỗi báo hủy Bác sĩ ${item.DoctorEmail}: ${err.message}`);
        }
      }
    }

    for (const item of noShows) {
      const d = new Date(item.AppointmentDate);
      const dateStr = `${String(d.getDate()).padStart(2, "0")}/${String(d.getMonth() + 1).padStart(2, "0")}/${d.getFullYear()}`;
      let timeStr = item.StartTime;
      if (timeStr instanceof Date) timeStr = timeStr.toISOString().substring(11, 16);
      else if (typeof timeStr === "string") timeStr = timeStr.substring(0, 5);

      if (item.Email) {
        try {
          await transporter.sendMail({
            from: `"Phòng Khám Đa Khoa" <${process.env.SMTP_USER}>`,
            to: item.Email,
            subject: "Thông báo: Lịch hẹn khám bệnh đã bị hủy do quá giờ",
            text: `Xin chào ${item.PatientName},\n\nPhòng khám ghi nhận bạn đã bỏ lỡ lịch hẹn vào ngày ${dateStr} lúc ${timeStr}.\nLịch hẹn của bạn đã tự động chuyển sang trạng thái hủy (Bỏ hẹn).\n\nNếu cần hỗ trợ, vui lòng liên hệ lại với phòng khám.\n\nTrân trọng!`,
          });
        } catch (err) {
          logger.error(`❌ Lỗi gửi email tới ${item.Email}: ${err.message}`);
        }
      }
      if (item.DoctorEmail) {
        try {
          await transporter.sendMail({
            from: `"Hệ thống Phòng Khám" <${process.env.SMTP_USER}>`,
            to: item.DoctorEmail,
            subject: `Hệ thống: Bệnh nhân ${item.PatientName} bỏ hẹn`,
            text: `Chào bác sĩ ${item.DoctorName},\n\nBệnh nhân ${item.PatientName} (Mã lịch: ${item.AppointmentId}) đã không đến khám đúng giờ vào ngày ${dateStr} lúc ${timeStr}. Ca khám này đã được hệ thống đánh dấu là Bỏ hẹn (No-show).\n\nTrân trọng.`,
          });
        } catch (err) {
          logger.error(`❌ Lỗi báo Bác sĩ ${item.DoctorEmail}: ${err.message}`);
        }
      }
    }

    for (const apt of reminders) {
      const d = new Date(apt.AppointmentDate);
      const dateStr = `${String(d.getDate()).padStart(2, "0")}/${String(d.getMonth() + 1).padStart(2, "0")}/${d.getFullYear()}`;
      let timeStr = apt.StartTime;
      if (timeStr instanceof Date) timeStr = timeStr.toISOString().substring(11, 16);
      else if (typeof timeStr === "string") timeStr = timeStr.substring(0, 5);

      if (apt.Email) {
        try {
          await transporter.sendMail({
            from: `"Phòng Khám Đa Khoa" <${process.env.SMTP_USER}>`,
            to: apt.Email,
            subject: "Nhắc nhở lịch hẹn khám bệnh",
            text: `Xin chào ${apt.PatientName},\n\nPhòng khám xin nhắc bạn có lịch hẹn khám bệnh vào ngày ${dateStr} lúc ${timeStr}.\nVui lòng đến đúng giờ để được phục vụ tốt nhất.\n\nTrân trọng!`,
          });
          logger.info(`[Email QT-5] ✅ Đã gửi nhắc lịch thành công tới Bệnh nhân ${apt.Email}`);
        } catch (err) {
          logger.error(`❌ Lỗi nhắc Bệnh nhân ${apt.Email}: ${err.message}`);
        }
      }
      if (apt.DoctorEmail) {
        try {
          await transporter.sendMail({
            from: `"Hệ thống Phòng Khám" <${process.env.SMTP_USER}>`,
            to: apt.DoctorEmail,
            subject: `Nhắc lịch: Khám bệnh nhân ${apt.PatientName}`,
            text: `Chào bác sĩ ${apt.DoctorName},\n\nHệ thống xin nhắc bác sĩ có lịch khám cho bệnh nhân ${apt.PatientName} (Mã lịch: ${apt.AppointmentId}) vào ngày ${dateStr} lúc ${timeStr}.\n\nTrân trọng.`,
          });
        } catch (err) {
          logger.error(`❌ Lỗi nhắc lịch Bác sĩ ${apt.DoctorEmail}: ${err.message}`);
        }
      }
    }
  } catch (err) {
    logger.error(`[QT-5] ❌ Lỗi thực thi job định thời: ${err.message}`);
  } finally {
    isReminderRunning = false;
  }
}, 60000);