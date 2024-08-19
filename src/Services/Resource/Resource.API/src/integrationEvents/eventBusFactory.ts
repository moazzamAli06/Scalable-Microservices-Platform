import RabbitMqEventBus from '../integrationEvents/rabbitMqEventBus';
import EventBus from '../integrationEvents/eventBus';

type EventBusType = 'rabbitmq'; // Define the possible event bus types

class EventBusFactory {
    static create(eventBusType: EventBusType, config?: any): EventBus {
        switch (eventBusType) {
            case 'rabbitmq':
                // You can use the config parameter if needed
                return new RabbitMqEventBus();
            default:
                throw new Error('Unsupported event bus type');
        }
    }
}

export default EventBusFactory;
