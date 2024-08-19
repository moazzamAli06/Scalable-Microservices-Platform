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
const amqplib_1 = __importDefault(require("amqplib"));
const eventBus_1 = __importDefault(require("../integrationEvents/eventBus")); // Ensure this is the correct path for your base class
class RabbitMqEventBus extends eventBus_1.default {
    constructor() {
        super();
        this.handlers = {};
    }
    connect() {
        return __awaiter(this, void 0, void 0, function* () {
            this.connection = yield amqplib_1.default.connect('amqp://guest:guest@localhost');
            this.channel = yield this.connection.createChannel();
        });
    }
    subscribe(event, handler) {
        return __awaiter(this, void 0, void 0, function* () {
            if (!this.handlers[event]) {
                this.handlers[event] = [];
            }
            this.handlers[event].push(handler);
            const queue = 'resource_onboardUser'; // event;
            const BROKER_NAME = 'promentum_event_bus';
            yield this.channel.assertExchange(BROKER_NAME, 'direct', { durable: false });
            yield this.channel.assertQueue(queue, { durable: false });
            // Bind the queue to the exchange with a routing key
            const routingKey = event;
            console.log(event);
            yield this.channel.bindQueue(queue, BROKER_NAME, routingKey);
            this.channel.consume(queue, (msg) => {
                if (msg) {
                    const messageContent = JSON.parse(msg.content.toString());
                    this.handlers[event].forEach((h) => h.handle(messageContent));
                }
            }, { noAck: true });
        });
    }
    publish(event, data) {
        return __awaiter(this, void 0, void 0, function* () {
            const queue = event;
            yield this.channel.assertQueue(queue, { durable: false });
            this.channel.sendToQueue(queue, Buffer.from(JSON.stringify(data)));
        });
    }
}
exports.default = RabbitMqEventBus;
