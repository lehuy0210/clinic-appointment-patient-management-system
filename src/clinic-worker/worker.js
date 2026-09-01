//Tất cả do AI sinh ra
require("dotenv").config();
const express = require("express");
const { Queue, Worker } = require("bullmq");
const IORedis = require("ioredis");
const sql = require("mssql");
const bcrypt = require("bcrypt");
const winston = require("winston");
const nodemailer = require("nodemailer");

const logger = winston.createLogger({
    level: process.env.LOG_LEVEL || 'debug',
    format: winston.format.combine(
        winston.format.timestamp({ format: 'DD-MM-YYYY HH:mm:ss' }),
        winston.format.printf(({ timestamp, level, message }) => {
            return `[${timestamp}] [${level.toUpperCase()}] ${message}`;
        })
    ),
    transports: [
        new winston.transports.Console()
    ],
});

const connection = new IORedis({
    host: process.env.REDIS_HOST,
    port: parseInt(process.env.REDIS_PORT),
    maxRetriesPerRequest: null,
});

const dbConfig = {
    server: process.env.DB_SERVER,
    database: process.env.DB_NAME,
    user: process.env.DB_USER,
    password: process.env.DB_PASSWORD,
    port: parseInt(process.env.DB_PORT),
    options: {
        encrypt: false, 
        trustServerCertificate: true, 
    },
};

const poolPromise = new sql.ConnectionPool(dbConfig)
    .connect()
    .then((pool) => {
        logger.info("✅ Đã kết nối thành công tới SQL Server");
        return pool;
    })
    .catch((err) => {
        logger.error(`❌ Lỗi kết nối SQL Server lúc khởi động: ${err.message}`);
        process.exit(1);
    });

const bookingQueue = new Queue("booking-queue", { connection });

const app = express();
app.use(express.json());

app.post("/api/internal/enqueue", async (req, res) => {
    try {
        const { JobId, Data } = req.body;
        const resolvedId = Data.id !== undefined ? Data.id : Data.Id;
        const {
            appointmentId, timeSlotId, statusId, medicalHistory, fullName,
            phoneNumber, email, gender, dateOfBirth, address
        } = Data;

        logger.info(`[Booking] ⏳ Xử lý trực tiếp Đặt lịch ID: ${appointmentId || 'N/A'}`);

        const pool = await poolPromise;
        const request = pool.request();

        let guestPasswordHash = null;
        if (!resolvedId && phoneNumber) {
            const saltRounds = 10;
            guestPasswordHash = await bcrypt.hash(phoneNumber, saltRounds);
        }

        let parsedDateOfBirth = null;
        if (dateOfBirth && typeof dateOfBirth === 'string' && dateOfBirth.trim() !== '') {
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
        request.input("StatusId", sql.NVarChar(10), statusId || "S-01");
        request.input("MedicalHistory", sql.NVarChar(100), medicalHistory || null);
        request.input("GuestPasswordHash", sql.NVarChar(100), guestPasswordHash);

        await request.execute("sp_BookingAppointment");

        logger.info(`[Booking] ✅ Đặt lịch ${appointmentId} THÀNH CÔNG.`);
        return res.status(200).json({ success: true, appointmentId });

    } catch (error) {
        logger.error(`[Booking] ❌ LỖI ĐẶT LỊCH: ${error.message}`);
        return res.status(409).json({ 
            success: false, 
            message: error.message 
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
    auth: {
        user: process.env.SMTP_USER, 
        pass: process.env.SMTP_PASS, 
    },
});

setInterval(async () => {
    try {
        logger.info(`[Auto_Confirm] ⏰ Đang quét CSDL kiểm tra lịch hẹn chờ xác nhận...`);
        
        const pool = await poolPromise;
        const request = pool.request();
        
        const dbResult = await request.execute("sp_ProcessUnsentConfirmations");
        const unsentList = dbResult.recordset || []; 

        if (unsentList.length > 0) {
            logger.info(`[Auto_Confirm] 🔎 Tìm thấy ${unsentList.length} lịch hẹn mới xác nhận (S-02). Đang gửi mail...`);
        } else {
            logger.info(`[Auto_Confirm] ℹ️ Không có lịch hẹn mới nào cần gửi mail xác nhận.`);
        }

        for (const appt of unsentList) {
            const d = new Date(appt.AppointmentDate);
            const dateStr = `${String(d.getDate()).padStart(2, '0')}/${String(d.getMonth() + 1).padStart(2, '0')}/${d.getFullYear()}`;
            let timeStr = appt.StartTime;
            if (timeStr instanceof Date) timeStr = timeStr.toISOString().substring(11, 16);
            else if (typeof timeStr === 'string') timeStr = timeStr.substring(0, 5);

            if (appt.Email) {
                try {
                    await transporter.sendMail({
                        from: `"Phòng Khám Đa Khoa" <${process.env.SMTP_USER}>`,
                        to: appt.Email,
                        subject: "Xác nhận thành công lịch hẹn khám bệnh",
                        text: `Xin chào ${appt.PatientName},\n\nLịch hẹn khám bệnh của bạn (Mã lịch: ${appt.AppointmentId}) vào lúc ${timeStr} ngày ${dateStr} với bác sĩ ${appt.DoctorName} đã được phòng khám xác nhận thành công.\n\nVui lòng đến đúng giờ nhé.\n\nTrân trọng!`,
                    });
                    logger.info(`[Auto_Confirm] ✅ Đã gửi email xác nhận tới Bệnh nhân: ${appt.Email}`);
                } catch (err) { logger.error(`[Auto_Confirm] ❌ Lỗi mail BN ${appt.Email}: ${err.message}`); }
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
                } catch (err) { logger.error(`[Auto_Confirm] ❌ Lỗi mail BS ${appt.DoctorEmail}: ${err.message}`); }
            }
        }
    } catch (err) {
        logger.error(`[Auto_Confirm] ❌ Lỗi quét mail xác nhận: ${err.message}`);
    }
}, 60000);


setInterval(async () => {
    logger.info(`[QT-5] 🔄 Đang quét CSDL để kiểm tra lịch quá hạn và nhắc hẹn...`);
    try {
        const pool = await poolPromise;
        const request = pool.request();
        
        const dbResult = await request.execute("sp_ProcessRemindersAndNoShows");
        const expiredHolds = dbResult.recordsets[0] || [];  
        const noShows = dbResult.recordsets[1] || []; 
        const reminders = dbResult.recordsets[2] || []; 

        if (expiredHolds.length > 0 || noShows.length > 0 || reminders.length > 0) {
            logger.info(`[QT-5] 📊 Thống kê: Hủy ${expiredHolds.length} giữ tạm | Bỏ hẹn ${noShows.length} | Gửi ${reminders.length} nhắc lịch.`);
        } else {
            logger.info(`[QT-5] ℹ️ Không có lịch hẹn quá hạn hoặc lịch cần nhắc nhở trong chu kỳ này.`);
        }
        
        for (const item of expiredHolds) {
            const d = new Date(item.AppointmentDate);
            const dateStr = `${String(d.getDate()).padStart(2, '0')}/${String(d.getMonth() + 1).padStart(2, '0')}/${d.getFullYear()}`;
            let timeStr = item.StartTime;
            if (timeStr instanceof Date) timeStr = timeStr.toISOString().substring(11, 16);
            else if (typeof timeStr === 'string') timeStr = timeStr.substring(0, 5);

            if (item.Email) {
                try {
                    await transporter.sendMail({
                        from: `"Phòng Khám Đa Khoa" <${process.env.SMTP_USER}>`,
                        to: item.Email,
                        subject: "Thông báo: Hủy lịch hẹn do quá hạn xác nhận",
                        text: `Xin chào ${item.PatientName},\n\nDo phòng khám không thể xác nhận lịch hẹn của bạn (dự kiến vào ${dateStr} lúc ${timeStr}) trong thời gian quy định, hệ thống đã tự động hủy lịch giữ tạm để nhường chỗ cho bệnh nhân khác.\n\nVui lòng đặt lại lịch mới nếu bạn vẫn có nhu cầu đến khám.\n\nTrân trọng!`,
                    });
                } catch (err) { logger.error(`❌ Lỗi gửi email tới ${item.Email}: ${err.message}`); }
            }
            if (item.DoctorEmail) {
                try {
                    await transporter.sendMail({
                        from: `"Hệ thống Phòng Khám" <${process.env.SMTP_USER}>`,
                        to: item.DoctorEmail,
                        subject: `Hệ thống: Hủy lịch khám của bệnh nhân ${item.PatientName}`,
                        text: `Chào bác sĩ ${item.DoctorName},\n\nBệnh nhân ${item.PatientName} (Mã lịch: ${item.AppointmentId}) có lịch hẹn khám vào ngày ${dateStr} lúc ${timeStr} nhưng đã quá hạn xác nhận. Hệ thống đã tự động giải phóng ca khám này.\n\nTrân trọng.`
                    });
                } catch (err) { logger.error(`❌ Lỗi báo hủy Bác sĩ ${item.DoctorEmail}: ${err.message}`); }
            }
        }

        for (const item of noShows) {
            const d = new Date(item.AppointmentDate);
            const dateStr = `${String(d.getDate()).padStart(2, '0')}/${String(d.getMonth() + 1).padStart(2, '0')}/${d.getFullYear()}`;
            let timeStr = item.StartTime;
            if (timeStr instanceof Date) timeStr = timeStr.toISOString().substring(11, 16);
            else if (typeof timeStr === 'string') timeStr = timeStr.substring(0, 5);

            if (item.Email) {
                try {
                    await transporter.sendMail({
                        from: `"Phòng Khám Đa Khoa" <${process.env.SMTP_USER}>`,
                        to: item.Email,
                        subject: "Thông báo: Lịch hẹn khám bệnh đã bị hủy do quá giờ",
                        text: `Xin chào ${item.PatientName},\n\nPhörn khám ghi nhận bạn đã bỏ lỡ lịch hẹn vào ngày ${dateStr} lúc ${timeStr}.\nLịch hẹn của bạn đã tự động chuyển sang trạng thái hủy (Bỏ hẹn).\n\nNếu cần hỗ trợ, vui lòng liên hệ lại với phòng khám.\n\nTrân trọng!`,
                    });
                } catch (err) { logger.error(`❌ Lỗi gửi email tới ${item.Email}: ${err.message}`); }
            }
            if (item.DoctorEmail) {
                try {
                    await transporter.sendMail({
                        from: `"Hệ thống Phòng Khám" <${process.env.SMTP_USER}>`,
                        to: item.DoctorEmail,
                        subject: `Hệ thống: Bệnh nhân ${item.PatientName} bỏ hẹn`,
                        text: `Chào bác sĩ ${item.DoctorName},\n\nBệnh nhân ${item.PatientName} (Mã lịch: ${item.AppointmentId}) đã không đến khám đúng giờ vào ngày ${dateStr} lúc ${timeStr}. Ca khám này đã được hệ thống đánh dấu là Bỏ hẹn (No-show).\n\nTrân trọng.`
                    });
                } catch (err) { logger.error(`❌ Lỗi báo Bác sĩ ${item.DoctorEmail}: ${err.message}`); }
            }
        }

        for (const apt of reminders) {
            const d = new Date(apt.AppointmentDate);
            const dateStr = `${String(d.getDate()).padStart(2, '0')}/${String(d.getMonth() + 1).padStart(2, '0')}/${d.getFullYear()}`;
            let timeStr = apt.StartTime;
            if (timeStr instanceof Date) timeStr = timeStr.toISOString().substring(11, 16);
            else if (typeof timeStr === 'string') timeStr = timeStr.substring(0, 5);

            if (apt.Email) {
                try {
                    await transporter.sendMail({
                        from: `"Phòng Khám Đa Khoa" <${process.env.SMTP_USER}>`,
                        to: apt.Email,
                        subject: "Nhắc nhở lịch hẹn khám bệnh",
                        text: `Xin chào ${apt.PatientName},\n\nPhòng khám xin nhắc bạn có lịch hẹn khám bệnh vào ngày ${dateStr} lúc ${timeStr}.\nVui lòng đến đúng giờ để được phục vụ tốt nhất.\n\nTrân trọng!`,
                    });
                    logger.info(`[Email QT-5] ✅ Đã gửi nhắc lịch thành công tới Bệnh nhân ${apt.Email}`);
                } catch (err) { logger.error(`❌ Lỗi nhắc Bệnh nhân ${apt.Email}: ${err.message}`); }
            }
            if (apt.DoctorEmail) {
                try {
                    await transporter.sendMail({
                        from: `"Hệ thống Phòng Khám" <${process.env.SMTP_USER}>`,
                        to: apt.DoctorEmail,
                        subject: `Nhắc lịch: Khám bệnh nhân ${apt.PatientName}`,
                        text: `Chào bác sĩ ${apt.DoctorName},\n\nHệ thống xin nhắc bác sĩ có lịch khám cho bệnh nhân ${apt.PatientName} (Mã lịch: ${apt.AppointmentId}) vào ngày ${dateStr} lúc ${timeStr}.\n\nTrân trọng.`
                    });
                } catch (err) { logger.error(`❌ Lỗi nhắc lịch Bác sĩ ${apt.DoctorEmail}: ${err.message}`); }
            }
        }
    } catch (err) {
        logger.error(`[QT-5] ❌ Lỗi thực thi job định thời: ${err.message}`);
    }
}, 1800000);