import { Request, Response, NextFunction } from 'express';
import logger from '../config/logger'; // Import the logger

// Define the error handler middleware
const errorHandler = (err: Error, req: Request, res: Response, next: NextFunction): void => {
    // Log the error details
    logger.error(err.message, err);

    // Send a generic error response
    res.status(500).send('Something went wrong!');
};

export default errorHandler;
