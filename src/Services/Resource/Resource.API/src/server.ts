import express, { Application } from 'express';
import config from './config/config';
import fs from 'fs';
import http from 'http';
import https from 'https';
import bodyParser from 'body-parser';
import cors from 'cors';
import helmet from 'helmet';
import swaggerUi from 'swagger-ui-express';
import  swaggerDocs   from './config/swagger';
import connectDB from './config/dbContext';
import logger from './config/logger';
import { authMiddleware } from './middlewares/authMiddleware';
import errorHandler from './middlewares/errorHandler';


import interestRoutes from './routes/interestRouter';
import userRoutes from './routes/userRouter';
import resourceTagRoutes from './routes/resourceTagRouter';
import categoryRoutes from './routes/categoryRouter';
import phaseRoutes from './routes/phaseRouter';
import ratingRoutes from './routes/ratingRouter';
import resourceRoutes from './routes/resourceRouter';
import historyRoutes from './routes/viewHistoryRouter';
import downloadRoutes from './routes/downloadHistoryRouter';

import { EventBusConfig } from './config/eventBusConfig';
import EventBusFactory from './integrationEvents/eventBusFactory';

import EventBus from './integrationEvents/eventBus';
import IdentityUserOnboardedIntegrationEventHandler from './integrationEvents/handlers/IdentityUserOnboardedIntegrationEventHandler';
import UserDeletedIntegrationEventHandler from './integrationEvents/handlers/UserDeletedIntegrationEventHandler';
import AddOrUpdateInterestIntegrationEventHandler from './integrationEvents/handlers/AddOrUpdateInterestIntegrationEventHandler';


const app: Application = express();
// Environment variables for ports
const HTTP_PORT: number = config.HTTP_PORT;
const HTTPS_PORT: number = config.HTTPS_PORT;

//app.use(authMiddleware); // Apply auth middleware globally or to specific routes

// Middleware
app.use(bodyParser.json());
app.use(bodyParser.urlencoded({ extended: true }));
app.use(cors());
app.use(helmet());


// Routes
app.use('/api/interests', interestRoutes);
app.use('/api/resourceTags', resourceTagRoutes);
app.use('/api/categories', categoryRoutes);
app.use('/api/phases', phaseRoutes);
app.use('/api/ratings', ratingRoutes);
app.use('/api/resources', resourceRoutes);
app.use('/api/histories', historyRoutes);
app.use('/api/downloads', downloadRoutes);
app.use('/api/users', userRoutes);

//// Swagger setup
//app.use('/api-docs', swaggerUi.serve, swaggerUi.setup(specs));


// Error handler middleware should be defined after all other middleware and routes
app.use(errorHandler);

// Event Bus configuration
const eventBusType: 'rabbitmq' = process.env.EVENT_BUS_TYPE as 'rabbitmq' || 'rabbitmq';
const eventBusConfig: EventBusConfig = {
    connectionString: config.EventBusConnection
};

async function configureEventBus() {
    try {
        const eventBus: EventBus = EventBusFactory.create(eventBusType, eventBusConfig);
        await eventBus.connect();
        await eventBus.subscribe('IdentityUserOnboardedIntegrationEvent', IdentityUserOnboardedIntegrationEventHandler);
        await eventBus.subscribe('AddOrUpdateInterestIntegrationEvent', AddOrUpdateInterestIntegrationEventHandler);
        await eventBus.subscribe('UserDeletedIntegrationEvent', UserDeletedIntegrationEventHandler);

        //console.log('Event Bus configured and subscriptions set up');
    } catch (error) {
        console.error('Error configuring Event Bus:', error);
    }
}

// Configure the event bus
configureEventBus();
// Setup Swagger
swaggerDocs(app);
// Connect to MongoDB and start the server
const startServer = async () => {
    try {
        // Connect to MongoDB
        await connectDB();

        // Creating HTTP and HTTPS servers
        const Http_server = http.createServer(app);
        
        if(config.ENVIRONMENT == "Production"){
            //console.log(config.Certificate_Path)
            
            const options: https.ServerOptions = {
                pfx: fs.readFileSync(config.Certificate_Path),
              passphrase: 'P@ssw0rd', // Replace with your actual passphrase
            };
            const Https_Server = https.createServer(options, app);
            // Starting HTTPS server
            Https_Server.listen(HTTPS_PORT, () => {
                //console.log(`HTTPS Server is running on port ${HTTPS_PORT}`);
            });
        }
        
        // Starting HTTP server
        Http_server.listen(HTTP_PORT, () => {
            //console.log(`HTTP Server is running on port ${HTTP_PORT}`);
        });
    } catch (err) {
        logger.error('Failed to start server:', err); // Log any errors during server start
        process.exit(1); // Exit process with failure
    }
};

// Start the server
startServer();