"use strict";
var __importDefault = (this && this.__importDefault) || function (mod) {
    return (mod && mod.__esModule) ? mod : { "default": mod };
};
Object.defineProperty(exports, "__esModule", { value: true });
const rabbitMqEventBus_1 = __importDefault(require("../integrationEvents/rabbitMqEventBus"));
class EventBusFactory {
    static create(eventBusType, config) {
        switch (eventBusType) {
            case 'rabbitmq':
                // You can use the config parameter if needed
                return new rabbitMqEventBus_1.default();
            default:
                throw new Error('Unsupported event bus type');
        }
    }
}
exports.default = EventBusFactory;
