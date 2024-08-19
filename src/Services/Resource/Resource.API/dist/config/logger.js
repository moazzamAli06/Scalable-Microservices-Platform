"use strict";
var __importDefault = (this && this.__importDefault) || function (mod) {
    return (mod && mod.__esModule) ? mod : { "default": mod };
};
Object.defineProperty(exports, "__esModule", { value: true });
const winston_1 = __importDefault(require("winston"));
const winston_daily_rotate_file_1 = __importDefault(require("winston-daily-rotate-file"));
// Define the format components
const { format } = winston_1.default;
const { combine, timestamp, printf, errors } = format;
// Define a custom log format
const logFormat = printf(({ level, message, timestamp, stack }) => {
    return `${timestamp} [${level}]: ${stack || message}`;
});
// Create a daily rotate file transport
const dailyRotateFileTransport = new winston_daily_rotate_file_1.default({
    filename: 'logs/%DATE%-results.log',
    datePattern: 'YYYY-MM-DD',
    maxSize: '20m',
    maxFiles: '14d',
    level: 'info',
});
// Define the logger configuration
const logger = winston_1.default.createLogger({
    level: 'info',
    format: combine(timestamp(), errors({ stack: true }), logFormat),
    transports: [
        new winston_1.default.transports.Console({ format: format.simple() }),
        dailyRotateFileTransport
    ]
});
exports.default = logger;
