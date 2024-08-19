import winston from 'winston';
import DailyRotateFile from 'winston-daily-rotate-file';

// Define the format components
const { format } = winston;
const { combine, timestamp, printf, errors } = format;

// Define a custom log format
const logFormat = printf(({ level, message, timestamp, stack }: { level: string; message: string; timestamp: string; stack?: string }) => {
    return `${timestamp} [${level}]: ${stack || message}`;
});

// Create a daily rotate file transport
const dailyRotateFileTransport = new DailyRotateFile({
    filename: 'logs/%DATE%-results.log',
    datePattern: 'YYYY-MM-DD',
    maxSize: '20m',
    maxFiles: '14d',
    level: 'info',
});

// Define the logger configuration
const logger = winston.createLogger({
    level: 'info',
    format: combine(
        timestamp(),
        errors({ stack: true }),
        logFormat
    ),
    transports: [
        new winston.transports.Console({ format: format.simple() }),
        dailyRotateFileTransport
    ]
});

export default logger;
