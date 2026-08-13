if (process.platform === "win32") {
    process.stdout.setDefaultEncoding("utf8");
    process.stderr.setDefaultEncoding("utf8");
}
require("dotenv").config();
const express = require("express");
const { Queue, Worker } = require("bullmq");
const IORedis = require("ioredis");
const sql = require("mssql/msnodesqlv8");
const bcrypt = require("bcrypt");
const winston = require("winston");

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
    driver: "msnodesqlv8",
    options: {
        instanceName: process.env.DB_INSTANCE,
        trustedConnection: !process.env.DB_USER,
        encrypt: false,
    },
};

const poolPromise = new sql.ConnectionPool(dbConfig)
    .connect()
    .then((pool) => {
        logger.info("✅ Đã kết nối thành công tới SQL Server (Global Pool)!");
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

const PORT = process.env.PORT;
app.listen(PORT, () => {
    logger.info(`🛡️ API nội bộ đang chạy tại port ${PORT} (Sẵn sàng nhận lệnh từ C#)`);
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
    {
        connection,
        concurrency: 3,
    },
);

worker.on("completed", async (job, returnvalue) => {
    logger.info(`[Booking_Create] ✅ HOÀN THÀNH JobID: ${job.id} | AppointmentId: ${returnvalue.appointmentId || 'N/A'}`);
    await connection.hset(`job-result:${job.id}`, "status", "SUCCESS", "message", returnvalue.message);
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