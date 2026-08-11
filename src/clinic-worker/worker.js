//Do AI sinh ra
if (process.platform === "win32") {
    process.stdout.setDefaultEncoding("utf8");
    process.stderr.setDefaultEncoding("utf8");
}
require("dotenv").config();
const { Worker } = require("bullmq");
const IORedis = require("ioredis");
const sql = require("mssql/msnodesqlv8");
const bcrypt = require("bcrypt");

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
        console.log("✅ Đã kết nối thành công tới SQL Server (Global Pool)!");
        return pool;
    })
    .catch((err) => {
        console.error("❌ Lỗi kết nối SQL Server lúc khởi động: ", err);
        process.exit(1);
    });

console.log("🚀 Worker cho BullMQ đã khởi động! Đang chờ job...");

const worker = new Worker(
    "booking-queue",
    async (job) => {
        console.log(`\n========================================`);
        console.log(`[NHẬN JOB MỚI] Job ID: ${job.id}`);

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
            };
        } catch (err) {
            console.error(`❌ Lỗi Database:`, err.message);
            throw err;
        }
    },
    {
        connection,
        concurrency: 3,
    },
);

worker.on("completed", async (job, returnvalue) => {
    console.log(`[JOB ${job.id}] ✅ HOÀN THÀNH: ${returnvalue.message}`);
    await connection.hset(`job-result:${job.id}`, "status", "SUCCESS", "message", returnvalue.message);
    await connection.expire(`job-result:${job.id}`, 30);
});

worker.on("failed", async (job, err) => {
    console.log(`[JOB ${job.id || "UNKNOWN"}] ❌ THẤT BẠI: ${err.message}`);
    if (job && job.id) {
        await connection.hset(`job-result:${job.id}`, "status", "FAILED", "message", err.message);
        await connection.expire(`job-result:${job.id}`, 30);
    }
});
