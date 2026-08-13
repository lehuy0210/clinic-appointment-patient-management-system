require('dotenv').config();
const IORedis = require('ioredis');
const winston = require('winston');

const logger = winston.createLogger({
    level: 'info',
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

const redis = new IORedis({
    host: process.env.REDIS_HOST,
    port: parseInt(process.env.REDIS_PORT),
    maxRetriesPerRequest: null,
});

async function clearCache() {
    try {
        logger.info("Đang tiến hành dọn rác Redis...");

        await redis.flushall();

        logger.info("✅ Đã xóa sạch toàn bộ rác trong Redis!");

        await redis.quit();
        process.exit(0);
    } catch (error) {
        logger.error(`❌ Lỗi khi dọn rác Redis: ${error.message}`);
        await redis.quit();
        process.exit(1);
    }
}

clearCache();