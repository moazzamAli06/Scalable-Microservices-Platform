const jwt = require('jsonwebtoken');
const axios = require('axios');

const authMiddleware = async (req, res, next) => {
    try {
        const token = req.header('Authorization').replace('Bearer ', '');
        if (!token) return res.status(401).send('Access denied. No token provided.');

        const decoded = jwt.verify(token, 'your_jwt_secret_or_public_key');
        const response = await axios.get('http://your-auth-service/api/validate', {
            headers: { Authorization: `Bearer ${token}` }
        });

        req.user = decoded;
        req.userRoles = response.data.roles;

        next();
    } catch (err) {
        res.status(400).send('Invalid token.');
    }
};

const authorize = (requiredRoles) => {
    return (req, res, next) => {
        const hasRole = requiredRoles.some(role => req.userRoles.includes(role));
        if (!hasRole) return res.status(403).send('Access denied. You do not have the required permissions.');
        next();
    };
};

module.exports = {
    authMiddleware,
    authorize
};
