const amqp = require('amqplib');
const EventBus = require('../integrationEvents/eventBus');

class RabbitMqEventBus extends EventBus {
    constructor() {
        super();
        this.handlers = {};
    }

    async connect() {
        this.connection = await amqp.connect('amqp://guest:guest@localhost');
        this.channel = await this.connection.createChannel();
    }

    async subscribe(event, handler) {
        if (!this.handlers[event]) {
            this.handlers[event] = [];
        }
        this.handlers[event].push(handler);

        const queue = 'resource_onboardUser'; //event;
        const BROKER_NAME = 'promentum_event_bus';
        await this.channel.assertExchange(BROKER_NAME, 'direct', { durable: false });
        await this.channel.assertQueue(queue, { durable: false });
        // Bind the queue to the exchange with a routing key
        const routingKey = event;
        console.log(event);
        await this.channel.bindQueue(queue, BROKER_NAME, routingKey);

        this.channel.consume(queue, (msg) => {
            const messageContent = JSON.parse(msg.content.toString());
            this.handlers[event].forEach((h) => h.handle(messageContent));
        }, { noAck: true });
    }

    async publish(event, data) {
        const queue = event;
        await this.channel.assertQueue(queue, { durable: false });
        this.channel.sendToQueue(queue, Buffer.from(JSON.stringify(data)));
    }
}

module.exports = RabbitMqEventBus;
