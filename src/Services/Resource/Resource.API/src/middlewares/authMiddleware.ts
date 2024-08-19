import { Request, Response, NextFunction } from 'express';
import jwt from 'jsonwebtoken';
import axios from 'axios';

// Define a custom interface to extend the Request object

export interface CustomRequest extends Request {
    user?: any; // Optional user property
    userRoles?: string[]; // Optional userRoles property
}

// Middleware to authenticate the user
const authMiddleware = async (req: CustomRequest, res: Response, next: NextFunction): Promise<void> => {
    //try {
    //    const token = ('Authorization')?.replace('Bearer ', '');
    //    if (!token) return res.status(401).send('Access denied. No token provided.');

    //    const decoded = jwt.verify(token, 'your_jwt_secret_or_public_key');
    //    const response = await axios.get('http://your-auth-service/api/validate', {
    //        headers: { Authorization: `Bearer ${token}` }
    //    });

    //    req.user = decoded;
    //    req.userRoles = response.data.roles;

    //    next();
    //} catch (err) {
    //    res.status(400).send('Invalid token.');
    //}
};

// Middleware to authorize based on required roles
const authorize = (requiredRoles: string[]) => {
    return (req: CustomRequest, res: Response, next: NextFunction): void => {
        //if (!req.userRoles) return res.status(403).send('Access denied. No roles assigned.');

        //const hasRole = requiredRoles.some(role => req.userRoles.includes(role));
        //if (!hasRole) return res.status(403).send('Access denied. You do not have the required permissions.');
        next();
    };
};

export {
    authMiddleware,
    authorize
};
