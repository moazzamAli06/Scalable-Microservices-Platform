"use strict";
var __importDefault = (this && this.__importDefault) || function (mod) {
    return (mod && mod.__esModule) ? mod : { "default": mod };
};
Object.defineProperty(exports, "__esModule", { value: true });
const logger_1 = __importDefault(require("../config/logger")); // Import the logger
// Define the error handler middleware
const errorHandler = (err, req, res, next) => {
    // Log the error details
    logger_1.default.error(err.message, err);
    // Send a generic error response
    res.status(500).send('Something went wrong!');
};
exports.default = errorHandler;
