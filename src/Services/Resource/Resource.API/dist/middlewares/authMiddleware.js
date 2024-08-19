"use strict";
var __awaiter = (this && this.__awaiter) || function (thisArg, _arguments, P, generator) {
    function adopt(value) { return value instanceof P ? value : new P(function (resolve) { resolve(value); }); }
    return new (P || (P = Promise))(function (resolve, reject) {
        function fulfilled(value) { try { step(generator.next(value)); } catch (e) { reject(e); } }
        function rejected(value) { try { step(generator["throw"](value)); } catch (e) { reject(e); } }
        function step(result) { result.done ? resolve(result.value) : adopt(result.value).then(fulfilled, rejected); }
        step((generator = generator.apply(thisArg, _arguments || [])).next());
    });
};
Object.defineProperty(exports, "__esModule", { value: true });
exports.authorize = exports.authMiddleware = void 0;
// Middleware to authenticate the user
const authMiddleware = (req, res, next) => __awaiter(void 0, void 0, void 0, function* () {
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
});
exports.authMiddleware = authMiddleware;
// Middleware to authorize based on required roles
const authorize = (requiredRoles) => {
    return (req, res, next) => {
        //if (!req.userRoles) return res.status(403).send('Access denied. No roles assigned.');
        //const hasRole = requiredRoles.some(role => req.userRoles.includes(role));
        //if (!hasRole) return res.status(403).send('Access denied. You do not have the required permissions.');
        next();
    };
};
exports.authorize = authorize;
