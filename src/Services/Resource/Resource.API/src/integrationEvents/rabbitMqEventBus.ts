import amqp, { Connection, Channel } from 'amqplib';
import EventBus from '../integrationEvents/eventBus'; // Ensure this is the correct path for your base class

interface EventHandler {
    handle(message: any): void;
}

class RabbitMqEventBus extends EventBus {
    private connection!: Connection;
    private channel!: Channel;
    private handlers: { [event: string]: EventHandler[] } = {};

    constructor() {
        super();
    }

    async connect(): Promise<void> {
        this.connection = await amqp.connect('amqp://guest:guest@localhost');
        this.channel = await this.connection.createChannel();
    }

    async subscribe(event: string, handler: EventHandler): Promise<void> {
        if (!this.handlers[event]) {
            this.handlers[event] = [];
        }
        this.handlers[event].push(handler);

        const queue = 'resource_onboardUser'; // event;
        const BROKER_NAME = 'promentum_event_bus';

        await this.channel.assertExchange(BROKER_NAME, 'direct', { durable: false });
        await this.channel.assertQueue(queue, { durable: false });
        // Bind the queue to the exchange with a routing key
        const routingKey = event;
        console.log(event);
        await this.channel.bindQueue(queue, BROKER_NAME, routingKey);

        this.channel.consume(queue, (msg) => {
            if (msg) {
                const messageContent = JSON.parse(msg.content.toString());
                this.handlers[event].forEach((h) => h.handle(messageContent));
            }
        }, { noAck: true });
    }

    async publish(event: string, data: any): Promise<void> {
        const queue = event;
        await this.channel.assertQueue(queue, { durable: false });
        this.channel.sendToQueue(queue, Buffer.from(JSON.stringify(data)));
    }
}

export default RabbitMqEventBus;
