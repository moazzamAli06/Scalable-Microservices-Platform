// config.ts
import * as dotenv from 'dotenv';

// Load environment variables from .env file
dotenv.config();

// Define an interface for the environment variables
interface Config {
  HTTP_PORT: number;
  HTTPS_PORT: number;
  HOST: string;
  Certificate_Path: string;
  ENVIRONMENT: string;
  MONGODB_URL: string;
  RABBITMQ_URL: string;
  EventBusConnection: string;
  EventBusPort: number;
  EventBusUserName: string;
  EventBusPassword: string;
  EventBusRetryCount: number;
  QueueName: string;
}

// Validate and convert environment variables
const getConfig = (): Config => {
  return {
    HTTP_PORT: Number(process.env.HTTP_PORT) || 6105,
    HTTPS_PORT: Number(process.env.HTTPS_PORT) || 6005,
    ENVIRONMENT: process.env.ENVIRONMENT || 'Development',
    HOST: process.env.HOST || 'localhost',
    Certificate_Path: process.env.Certificate_Path,
    MONGODB_URL: process.env.MONGODB_URL || 'mongodb://localhost:27017/Promentum-ResourceDb',
    RABBITMQ_URL: process.env.RABBITMQ_URL || 'amqp://guest:guest@rabbitmq:5672',
    EventBusConnection: process.env.EventBusConnection || 'rabbitmq',
    EventBusPort: Number(process.env.EventBusPort) || 5672,
    EventBusUserName: process.env.EventBusUserName || 'guest',
    EventBusPassword: process.env.EventBusPassword || 'guest',
    EventBusRetryCount: Number(process.env.EventBusRetryCount) || 5,
    QueueName: process.env.QueueName || 'Resource_Queue',
  };
};

// Export the config
const config = getConfig();
export default config;
