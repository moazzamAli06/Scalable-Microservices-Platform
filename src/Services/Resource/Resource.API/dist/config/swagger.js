"use strict";
var __importDefault = (this && this.__importDefault) || function (mod) {
    return (mod && mod.__esModule) ? mod : { "default": mod };
};
Object.defineProperty(exports, "__esModule", { value: true });
const swagger_jsdoc_1 = __importDefault(require("swagger-jsdoc"));
const swagger_ui_express_1 = __importDefault(require("swagger-ui-express"));
const config_1 = __importDefault(require("./config"));
const HTTP_PORT = parseInt(config_1.default.HTTP_PORT.toString(), 10);
const HTTPS_PORT = parseInt(config_1.default.HTTPS_PORT.toString(), 10);
// Set the host from environment or use default
const host = config_1.default.HOST;
// Swagger definition
const swaggerDefinition = {
    openapi: '3.0.0',
    info: {
        title: 'Resource API',
        version: '1.0.0',
        description: 'API documentation for application resources',
    },
    servers: [
        {
            url: `https://${host}:${HTTPS_PORT}`,
            description: 'Resource Api'
        },
        {
            url: `http://${host}:${HTTP_PORT}`,
            description: 'Resource Api'
        }
    ],
};
//console.log(`https://${host}:${HTTPS_PORT}`);
// Options for the swagger docs
const options = {
    swaggerDefinition,
    apis: ['./src/routes/*.ts'], // Path to your route files
};
// Initialize swagger-jsdoc
const swaggerSpec = (0, swagger_jsdoc_1.default)(options);
// Serve swagger docs
const swaggerDocs = (app) => {
    app.use('/swagger/index.html', swagger_ui_express_1.default.serve, swagger_ui_express_1.default.setup(swaggerSpec));
};
exports.default = swaggerDocs;
