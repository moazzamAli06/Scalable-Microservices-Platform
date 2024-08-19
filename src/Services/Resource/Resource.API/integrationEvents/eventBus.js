class EventBus {
    async connect() {
        throw new Error('connect method must be implemented');
    }

    async subscribe(event, handler) {
        throw new Error('subscribe method must be implemented');
    }

    async publish(event, data) {
        throw new Error('publish method must be implemented');
    }
}

module.exports = EventBus;
