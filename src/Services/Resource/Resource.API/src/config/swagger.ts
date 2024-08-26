import swaggerJsdoc, { Options } from 'swagger-jsdoc';
import swaggerUi from 'swagger-ui-express';
import { Express } from 'express';

const HTTP_PORT: number = parseInt(process.env.HTTP_PORT || '6105', 10);
const HTTPS_PORT: number = parseInt(process.env.HTTPS_PORT || '6005', 10);
// Set the host from environment or use default
const host = process.env.HOST || 'localhost';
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
console.log(`https://${host}:${HTTPS_PORT}`);
// Options for the swagger docs
const options: Options = {
    swaggerDefinition,
    apis: ['./src/routes/*.ts'], // Path to your route files
};

// Initialize swagger-jsdoc
const swaggerSpec = swaggerJsdoc(options);

// Serve swagger docs
const swaggerDocs = (app: Express): void => {
    app.use('/swagger/index.html', swaggerUi.serve, swaggerUi.setup(swaggerSpec));
};

export default swaggerDocs;
