import amqp, { Connection, Channel, ConsumeMessage } from 'amqplib';
import EventBus from '../integrationEvents/eventBus'; // Ensure this is the correct path for your base class

interface EventHandler {
    handle(message: any): Promise<void>;
}

class RabbitMqEventBus extends EventBus {
    private connection!: Connection;
    private readonly RABBITMQ_URL: string;
    private channel!: Channel;
    private handlers: { [event: string]: EventHandler[] } = {};

    constructor() {
        super();
        this.RABBITMQ_URL = process.env.RABBITMQ_URL || 'amqp://guest:guest@localhost:5672';
    }

    async connect(): Promise<void> {
        this.connection = await amqp.connect(this.RABBITMQ_URL);
        this.channel = await this.connection.createChannel();
    }

    async subscribe(event: string, handler: EventHandler): Promise<void> {
        if (!this.handlers[event]) {
            this.handlers[event] = [];
        }
        this.handlers[event].push(handler);

        const queue = process.env.QueueName || 'Resource_Queue'; // event;
        const BROKER_NAME = 'promentum_event_bus';

        await this.channel.assertExchange(BROKER_NAME, 'direct', { durable: true });
        await this.channel.assertQueue(queue, { durable: true });
        // Bind the queue to the exchange with a routing key
        const routingKey = event;
        await this.channel.bindQueue(queue, BROKER_NAME, routingKey);

        this.channel.consume(queue, async (msg) => {
            if (msg) {
                const messageContent = JSON.parse(msg.content.toString());

                try {
                    // Attempt to handle the message
                    for (const h of this.handlers[event]) {
                        await h.handle(messageContent);
                    }

                    // Acknowledge the message only if all handlers process it successfully
                    this.channel.ack(msg);
                } catch (error) {
                    console.error(`Error processing message: ${error.message}`);

                    // If processing fails, reject the message and requeue it
                    this.channel.nack(msg, false, true);
                }
            }
        }, { noAck: false }); // Ensure `noAck` is set to `false` to enable manual acknowledgment
    }

    async publish(event: string, data: any): Promise<void> {
        const queue = event;
        await this.channel.assertQueue(queue, { durable: true });
        this.channel.sendToQueue(queue, Buffer.from(JSON.stringify(data)), {
            persistent: true
        });
    }
}

export default RabbitMqEventBus;
