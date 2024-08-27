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
var __importDefault = (this && this.__importDefault) || function (mod) {
    return (mod && mod.__esModule) ? mod : { "default": mod };
};
Object.defineProperty(exports, "__esModule", { value: true });
const express_1 = __importDefault(require("express"));
const config_1 = __importDefault(require("./config/config"));
const fs_1 = __importDefault(require("fs"));
const http_1 = __importDefault(require("http"));
const https_1 = __importDefault(require("https"));
const body_parser_1 = __importDefault(require("body-parser"));
const cors_1 = __importDefault(require("cors"));
const helmet_1 = __importDefault(require("helmet"));
const swagger_1 = __importDefault(require("./config/swagger"));
const dbContext_1 = __importDefault(require("./config/dbContext"));
const logger_1 = __importDefault(require("./config/logger"));
const errorHandler_1 = __importDefault(require("./middlewares/errorHandler"));
const interestRouter_1 = __importDefault(require("./routes/interestRouter"));
const userRouter_1 = __importDefault(require("./routes/userRouter"));
const resourceTagRouter_1 = __importDefault(require("./routes/resourceTagRouter"));
const categoryRouter_1 = __importDefault(require("./routes/categoryRouter"));
const phaseRouter_1 = __importDefault(require("./routes/phaseRouter"));
const ratingRouter_1 = __importDefault(require("./routes/ratingRouter"));
const resourceRouter_1 = __importDefault(require("./routes/resourceRouter"));
const viewHistoryRouter_1 = __importDefault(require("./routes/viewHistoryRouter"));
const downloadHistoryRouter_1 = __importDefault(require("./routes/downloadHistoryRouter"));
const eventBusFactory_1 = __importDefault(require("./integrationEvents/eventBusFactory"));
const IdentityUserOnboardedIntegrationEventHandler_1 = __importDefault(require("./integrationEvents/handlers/IdentityUserOnboardedIntegrationEventHandler"));
const app = (0, express_1.default)();
// Environment variables for ports
const HTTP_PORT = parseInt('80', 10);
const HTTPS_PORT = parseInt('443', 10);
console.log(config_1.default.Certificate_Path);
// HTTPS options configuration
const options = {
    pfx: fs_1.default.readFileSync(config_1.default.Certificate_Path),
    passphrase: 'P@ssw0rd', // Replace with your actual passphrase
};
//app.use(authMiddleware); // Apply auth middleware globally or to specific routes
// Middleware
app.use(body_parser_1.default.json());
app.use(body_parser_1.default.urlencoded({ extended: true }));
app.use((0, cors_1.default)());
app.use((0, helmet_1.default)());
// Routes
app.use('/api/interests', interestRouter_1.default);
app.use('/api/resourceTags', resourceTagRouter_1.default);
app.use('/api/categories', categoryRouter_1.default);
app.use('/api/phases', phaseRouter_1.default);
app.use('/api/ratings', ratingRouter_1.default);
app.use('/api/resources', resourceRouter_1.default);
app.use('/api/histories', viewHistoryRouter_1.default);
app.use('/api/downloads', downloadHistoryRouter_1.default);
app.use('/api/users', userRouter_1.default);
//// Swagger setup
//app.use('/api-docs', swaggerUi.serve, swaggerUi.setup(specs));
// Error handler middleware should be defined after all other middleware and routes
app.use(errorHandler_1.default);
// Event Bus configuration
const eventBusType = process.env.EVENT_BUS_TYPE || 'rabbitmq';
const eventBusConfig = {
    connectionString: config_1.default.EventBusConnection
};
function configureEventBus() {
    return __awaiter(this, void 0, void 0, function* () {
        try {
            const eventBus = eventBusFactory_1.default.create(eventBusType, eventBusConfig);
            yield eventBus.connect();
            yield eventBus.subscribe('IdentityUserOnboardedIntegrationEvent', IdentityUserOnboardedIntegrationEventHandler_1.default);
            console.log('Event Bus configured and subscriptions set up');
        }
        catch (error) {
            console.error('Error configuring Event Bus:', error);
        }
    });
}
// Configure the event bus
configureEventBus();
// Setup Swagger
(0, swagger_1.default)(app);
// Connect to MongoDB and start the server
const startServer = () => __awaiter(void 0, void 0, void 0, function* () {
    try {
        // Connect to MongoDB
        yield (0, dbContext_1.default)();
        // Creating HTTP and HTTPS servers
        const Http_server = http_1.default.createServer(app);
        const Https_Server = https_1.default.createServer(options, app);
        // Starting HTTPS server
        Https_Server.listen(HTTPS_PORT, () => {
            console.log(`HTTPS Server is running on port ${HTTPS_PORT}`);
        });
        // Starting HTTP server
        Http_server.listen(HTTP_PORT, () => {
            console.log(`HTTP Server is running on port ${HTTP_PORT}`);
        });
    }
    catch (err) {
        logger_1.default.error('Failed to start server:', err); // Log any errors during server start
        process.exit(1); // Exit process with failure
    }
});
// Start the server
startServer();
