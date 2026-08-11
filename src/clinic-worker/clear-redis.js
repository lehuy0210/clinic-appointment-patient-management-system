require('dotenv').config();
const IORedis = require('ioredis');

const redis = new IORedis({
    host: process.env.REDIS_HOST,
    port: process.env.REDIS_PORT
});

async function clearCache() {
    console.log("Đang tiến hành dọn rác Redis...");
    await redis.flushall();
    console.log("✅ Đã xóa sạch toàn bộ rác trong Redis!");
    process.exit(0);
}

clearCache();