if (process.platform === "win32") {
    process.stdout.setDefaultEncoding("utf8");
    process.stderr.setDefaultEncoding("utf8");
}
require("dotenv").config();
const { Worker } = require("bullmq");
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

logger.info("🚀 Worker cho BullMQ đã khởi động! Đang chờ job...");

const worker = new Worker(
    "booking-queue",
    async (job) => {
        const {
            appointmentId,
            Id,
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

        logger.info(`[Booking_Create] ⏳ Bắt đầu xử lý JobID: ${job.id} | AppointmentId: ${appointmentId || 'N/A'} | UserId: ${Id || 'Bệnh nhân đăng ký nhanh'}`);

        try {
            const pool = await poolPromise;
            const request = pool.request();

            let guestPasswordHash = null;
            if (!Id && phoneNumber) {
                const saltRounds = 10;
                guestPasswordHash = await bcrypt.hash(phoneNumber, saltRounds);
            }

            request.input("AppointmentId", sql.NVarChar(10), appointmentId);
            request.input("Id", sql.Int, Id || null);
            request.input("FullName", sql.NVarChar(50), fullName || null);
            request.input("PhoneNumber", sql.NVarChar(15), phoneNumber || null);
            request.input("Email", sql.NVarChar(100), email || null);
            request.input("Gender", sql.NVarChar(10), gender || null);
            request.input("DateOfBirth", sql.Date, dateOfBirth ? new Date(dateOfBirth) : null);
            request.input("Address", sql.NVarChar(100), address || null);
            request.input("TimeSlotId", sql.NVarChar(10), timeSlotId);
            request.input("StatusId", sql.NVarChar(10), statusId || "S-01");
            request.input("MedicalHistory", sql.NVarChar(100), medicalHistory || null);
            request.input("GuestPasswordHash", sql.NVarChar(100), guestPasswordHash);

            await request.execute("sp_BookingAppointment");

            return {
                success: true,
                message: `Ghi CSDL thành công! Id tài khoản: ${Id || "Đã có tài khoản"}`,
                appointmentId: appointmentId,
                userId: Id
            };
        } catch (err) {
            logger.error(`[Booking_Create] ❌ LỖI DB tại JobID: ${job.id} | AppointmentId: ${appointmentId || 'N/A'} | UserId: ${Id || 'Khách vãng lai'} | Chi tiết: ${err.message}`);
            throw err;
        }
    },
    {
        connection,
        concurrency: 3,
    },
);

worker.on("completed", async (job, returnvalue) => {
    logger.info(`[Booking_Create] ✅ HOÀN THÀNH JobID: ${job.id} | AppointmentId: ${returnvalue.appointmentId || 'N/A'} | UserId: ${returnvalue.userId || 'Khách vãng lai'}`);
    await connection.hset(`job-result:${job.id}`, "status", "SUCCESS", "message", returnvalue.message);
    await connection.expire(`job-result:${job.id}`, 30);
});

worker.on("failed", async (job, err) => {
    const aptId = job?.data?.appointmentId || "N/A";
    const uId = job?.data?.Id || "Bệnh nhân đăng ký nhanh";

    logger.error(`[Booking_Create] 💥 THẤT BẠI JobID: ${job?.id || "UNKNOWN"} | AppointmentId: ${aptId} | UserId: ${uId} | Nguyên nhân: ${err.message}`);

    if (job && job.id) {
        await connection.hset(`job-result:${job.id}`, "status", "FAILED", "message", err.message);
        await connection.expire(`job-result:${job.id}`, 30);
    }
});