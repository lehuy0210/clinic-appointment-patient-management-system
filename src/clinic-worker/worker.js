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
        winston.format.timestamp({ format: 'YYYY-MM-DD HH:mm:ss' }),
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

// BR-02, BR-03, BR-04: Luồng đặt lịch được chuyển vào queue để xử lý tập trung
// bởi sp_BookingAppointment ở tầng CSDL.
app.post("/api/internal/enqueue", async (req, res) => {
    try {
        const { JobId, Data } = req.body;

        await bookingQueue.add("process-booking", Data, {
            jobId: JobId,
            removeOnComplete: true,
            removeOnFail: true
        });

        logger.info(`📥 Đã nhận lệnh từ C# và đưa Job ${JobId} vào Queue thành công.`);
        res.status(200).json({ success: true });
    } catch (error) {
        logger.error(`❌ Lỗi API Enqueue: ${error.message}`);
        res.status(500).json({ success: false, message: error.message });
    }
});

const PORT = process.env.PORT || 4000;
app.listen(PORT, () => {
    logger.info(`🛡️ API nội bộ đang chạy tại port ${PORT}`);
});

const worker = new Worker(
    "booking-queue",
    async (job) => {
        const resolvedId = job.data.id !== undefined ? job.data.id : job.data.Id;
        const {
            appointmentId,
            timeSlotId,
            statusId,
            medicalHistory,
            fullName,
            phoneNumber,
            email,
            gender,
            dateOfBirth,
            address,
        } = job.data;

        logger.info(`[Booking_Create] ⏳ Bắt đầu gọi T-SQL xử lý JobID: ${job.id} | AppointmentId: ${appointmentId || 'N/A'}`);

        try {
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

            return {
                success: true,
                message: `Ghi CSDL thành công!`,
                appointmentId: appointmentId, 
                userId: resolvedId
            };
        } catch (err) {
            logger.error(`[Booking_Create] ❌ LỖI DB tại JobID: ${job.id} | Chi tiết: ${err.message}`);
            throw err;
        }
    },
    { connection, concurrency: 3 }
);

worker.on("completed", async (job, returnvalue) => {
    logger.info(`[Booking_Create] ✅ HOÀN THÀNH JobID: ${job.id} | AppointmentId: ${returnvalue.appointmentId || 'N/A'}`);
    
    await connection.hset(
        `job-result:${job.id}`, 
        "status", "SUCCESS", 
        "message", returnvalue.message,
        "appointmentId", returnvalue.appointmentId
    );
    
    await connection.expire(`job-result:${job.id}`, 30);
});

worker.on("failed", async (job, err) => {
    const aptId = job?.data?.appointmentId || "N/A";
    logger.error(`[Booking_Create] 💥 THẤT BẠI JobID: ${job?.id || "UNKNOWN"} | AppointmentId: ${aptId} | Nguyên nhân: ${err.message}`);

    if (job && job.id) {
        await connection.hset(`job-result:${job.id}`, "status", "FAILED", "message", err.message);
        await connection.expire(`job-result:${job.id}`, 30);
    }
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

const reminderQueue = new Queue("reminder-queue", { connection });

async function setupCronJobs() {
    await reminderQueue.add("qt5-email-sweeper", {}, {
        repeat: { pattern: "*/30 * * * *" }, 
        removeOnComplete: true,
        removeOnFail: true
    });
    logger.info("⏱️ Đã lên lịch Job QT-5: Quét bỏ hẹn (S-06) và nhắc lịch Email thành công.");
}
setupCronJobs();

// eslint-disable-next-line no-unused-vars
const reminderWorker = new Worker(
    "reminder-queue",
    async () => {
        logger.info(`[QT-5] 🔄 Đang quét CSDL để kiểm tra hết hạn S-01, cập nhật S-06 và nhắc hẹn...`);
        try {
            const pool = await poolPromise;
            const request = pool.request();
            
            const dbResult = await request.execute("sp_ProcessRemindersAndNoShows");
            const expiredHolds = dbResult.recordsets[0] || [];  
            const noShows = dbResult.recordsets[1] || []; 
            const reminders = dbResult.recordsets[2] || []; 

            logger.info(`[QT-5] 📊 Thống kê: Hủy ${expiredHolds.length} đơn giữ tạm | Chuyển ${noShows.length} ca sang S-06 | Gửi ${reminders.length} email nhắc hẹn.`);

            for (const item of expiredHolds) {
                // Gửi Bệnh nhân
                if (item.Email) {
                    try {
                        await transporter.sendMail({
                            from: `"Phòng Khám Đa Khoa" <${process.env.SMTP_USER}>`,
                            to: item.Email,
                            subject: "Thông báo: Hủy lịch hẹn do quá hạn xác nhận",
                            text: `Xin chào ${item.PatientName},\n\nDo phòng khám không thể xác nhận lịch hẹn của bạn trong thời gian quy định (trước 4 tiếng), hệ thống đã tự động hủy lịch giữ tạm để nhường chỗ cho bệnh nhân khác.\n\nVui lòng đặt lại lịch mới nếu bạn vẫn có nhu cầu đến khám.\n\nTrân trọng!`,
                        });
                        logger.info(`[Email S-05] ✅ Đã gửi email báo hủy giữ tạm tới ${item.Email}`);
                    } catch (mailErr) {
                        logger.error(`[Email S-05] ❌ Lỗi gửi email tới ${item.Email}: ${mailErr.message}`);
                    }
                }
                
                if (item.DoctorEmail) {
                    try {
                        await transporter.sendMail({
                            from: `"Hệ thống Phòng Khám" <${process.env.SMTP_USER}>`,
                            to: item.DoctorEmail,
                            subject: `Hệ thống: Hủy lịch khám của bệnh nhân ${item.PatientName}`,
                            text: `Chào bác sĩ ${item.DoctorName},\n\nBệnh nhân ${item.PatientName} (Mã lịch: ${item.AppointmentId}) đã quá hạn xác nhận lịch khám (Sát giờ khám). Hệ thống đã tự động giải phóng ca khám này.\n\nTrân trọng.`
                        });
                        logger.info(`[Email S-05] ✅ Đã báo hủy ca khám cho Bác sĩ tới ${item.DoctorEmail}`);
                    } catch (mailErr) {
                        logger.error(`[Email S-05] ❌ Lỗi báo hủy Bác sĩ ${item.DoctorEmail}: ${mailErr.message}`);
                    }
                }
            }

            for (const item of noShows) {
                const d = new Date(item.AppointmentDate);
                const dateStr = `${String(d.getDate()).padStart(2, '0')}/${String(d.getMonth() + 1).padStart(2, '0')}/${d.getFullYear()}`;
                
                if (item.Email) {
                    try {
                        await transporter.sendMail({
                            from: `"Phòng Khám Đa Khoa" <${process.env.SMTP_USER}>`,
                            to: item.Email,
                            subject: "Thông báo: Lịch hẹn khám bệnh đã bị hủy do quá giờ",
                            text: `Xin chào ${item.PatientName},\n\nPhòng khám ghi nhận bạn đã bỏ lỡ lịch hẹn vào ngày ${dateStr}.\nLịch hẹn của bạn đã tự động chuyển sang trạng thái hủy (Bỏ hẹn).\n\nNếu cần hỗ trợ, vui lòng liên hệ lại với phòng khám.\n\nTrân trọng!`,
                        });
                        logger.info(`[Email S-06] ✅ Đã gửi email cảnh báo bỏ hẹn tới ${item.Email}`);
                    } catch (mailErr) {
                        logger.error(`[Email S-06] ❌ Lỗi gửi email tới ${item.Email}: ${mailErr.message}`);
                    }
                }
                
                if (item.DoctorEmail) {
                    try {
                        await transporter.sendMail({
                            from: `"Hệ thống Phòng Khám" <${process.env.SMTP_USER}>`,
                            to: item.DoctorEmail,
                            subject: `Hệ thống: Bệnh nhân ${item.PatientName} bỏ hẹn`,
                            text: `Chào bác sĩ ${item.DoctorName},\n\nBệnh nhân ${item.PatientName} (Mã lịch: ${item.AppointmentId}) đã không đến khám đúng giờ vào ngày ${dateStr}. Ca khám này đã được hệ thống tự động đánh dấu là Bỏ hẹn (No-show).\n\nTrân trọng.`
                        });
                        logger.info(`[Email S-06] ✅ Đã báo bỏ hẹn cho Bác sĩ tới ${item.DoctorEmail}`);
                    } catch (mailErr) {
                        logger.error(`[Email S-06] ❌ Lỗi báo Bác sĩ ${item.DoctorEmail}: ${mailErr.message}`);
                    }
                }
            }

            for (const apt of reminders) {
                const d = new Date(apt.AppointmentDate);
                const dateStr = `${String(d.getDate()).padStart(2, '0')}/${String(d.getMonth() + 1).padStart(2, '0')}/${d.getFullYear()}`;
                let timeStr = apt.StartTime;
                if (timeStr instanceof Date) {
                    timeStr = timeStr.toISOString().substring(11, 16);
                }

                if (apt.Email) {
                    try {
                        await transporter.sendMail({
                            from: `"Phòng Khám Đa Khoa" <${process.env.SMTP_USER}>`,
                            to: apt.Email,
                            subject: "Nhắc nhở lịch hẹn khám bệnh",
                            text: `Xin chào ${apt.PatientName},\n\nPhòng khám xin nhắc bạn có lịch hẹn khám bệnh vào ngày ${dateStr} lúc ${timeStr}.\nVui lòng đến đúng giờ để được phục vụ tốt nhất.\n\nTrân trọng!`,
                        });
                        logger.info(`[Email QT-5] ✅ Đã gửi nhắc lịch thành công tới Bệnh nhân ${apt.Email}`);
                    } catch (mailErr) {
                        logger.error(`[Email QT-5] ❌ Lỗi nhắc Bệnh nhân ${apt.Email}: ${mailErr.message}`);
                    }
                }
                
                if (apt.DoctorEmail) {
                    try {
                        await transporter.sendMail({
                            from: `"Hệ thống Phòng Khám" <${process.env.SMTP_USER}>`,
                            to: apt.DoctorEmail,
                            subject: `Nhắc lịch: Khám bệnh nhân ${apt.PatientName}`,
                            text: `Chào bác sĩ ${apt.DoctorName},\n\nHệ thống xin nhắc bác sĩ có lịch khám cho bệnh nhân ${apt.PatientName} (Mã lịch: ${apt.AppointmentId}) vào ngày ${dateStr} lúc ${timeStr}.\n\nTrân trọng.`
                        });
                        logger.info(`[Email QT-5] ✅ Đã gửi nhắc lịch thành công tới Bác sĩ ${apt.DoctorEmail}`);
                    } catch (mailErr) {
                        logger.error(`[Email QT-5] ❌ Lỗi nhắc lịch Bác sĩ ${apt.DoctorEmail}: ${mailErr.message}`);
                    }
                }
            }

            return { 
                success: true, 
                expiredHolds: expiredHolds.length, 
                noShowsUpdated: noShows.length, 
                emailsSent: reminders.length 
            };
        } catch (err) {
            logger.error(`[QT-5] ❌ Lỗi thực thi job định thời: ${err.message}`);
            throw err;
        }
    },
    { connection, concurrency: 1 }
);