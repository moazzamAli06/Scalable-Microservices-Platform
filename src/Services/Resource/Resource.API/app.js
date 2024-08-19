'use strict';
var debug = require('debug')('my express app');
var express = require('express');
var applicationDbContextConnect = require('./config/applicationDbContext');
var logger = require('./config/logger');
var errorHandler = require('./middlewares/errorHandler');
var swaggerDocs = require('./config/swagger');

// Import routes
const userRoutes = require('./routes/userRoutes');
const ratingRoutes = require('./routes/ratingRoutes');
const categoryRoutes = require('./routes/categoryRoutes');
const interestRoutes = require('./routes/interestRoutes');
const resourceTagRoutes = require('./routes/resourceTagRoutes');
const phaseRoutes = require('./routes/phaseRoutes');
const resourceRoutes = require('./routes/resourceRoutes');
const viewHistoryRoutes = require('./routes/viewHistoryRoutes');
const downloadRoutes = require('./routes/downloadHistoryRoutes');

var EventBusFactory = require('./integrationEvents/eventBusFactory');
var IdentityUserOnboardedIntegrationEvent = require('./integrationEvents/events/IdentityUserOnboardedIntegrationEvent');
var IdentityUserOnboardedIntegrationEventHandler = require('./integrationEvents/handlers/IdentityUserOnboardedIntegrationEventHandler');

var app = express();
// event bus configuration

const eventBusType = process.env.EVENT_BUS_TYPE || 'rabbitmq';
const eventBusConfig = {
    connectionString: process.env.AZURE_SERVICE_BUS_CONNECTION_STRING
};

async function configureEventBus() {
    const eventBus = EventBusFactory.create(eventBusType, eventBusConfig);
    await eventBus.connect();
    await eventBus.subscribe('IdentityUserOnboardedIntegrationEvent', IdentityUserOnboardedIntegrationEventHandler);

    console.log('Event Bus configured and subscriptions set up');
}

// Call the event bus configuration when starting the server
configureEventBus().catch(err => console.error('Failed to configure event bus:', err));

// database configuration
applicationDbContextConnect();

// Health check endpoint
app.get('/health', (req, res) => res.send('Service is healthy'));

// Error handling middleware
app.use(errorHandler);

// Use routes
app.use('/api/users', userRoutes);
app.use('/api/ratings', ratingRoutes);
app.use('/api/categories', categoryRoutes);
app.use('/api/interests', interestRoutes);
app.use('/api/resource-tags', resourceTagRoutes);
app.use('/api/phases', phaseRoutes);
app.use('/api/resources', resourceRoutes);
app.use('/api/histories', viewHistoryRoutes);
app.use('/api/downloads', downloadRoutes);

// Setup Swagger
swaggerDocs(app);

// Start the server
const port = process.env.PORT || 3000;
app.listen(port, () => console.log(`Server running on port ${port}`));