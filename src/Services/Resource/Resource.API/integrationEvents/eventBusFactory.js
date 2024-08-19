const RabbitMqEventBus = require('../integrationEvents/rabbitMqEventBus');

class EventBusFactory {
    static create(eventBusType, config) {
        switch (eventBusType) {
            case 'rabbitmq':
                return new RabbitMqEventBus();
            default:
                throw new Error('Unsupported event bus type');
        }
    }
}

module.exports = EventBusFactory;
