abstract class EventBus {
    /**
     * Connects to the event bus.
     * Must be implemented by subclasses.
     */
    abstract connect(): Promise<void>;

    /**
     * Subscribes to an event with a specific handler.
     * @param event The event name to subscribe to.
     * @param handler The handler to call when the event occurs.
     */
    abstract subscribe(event: string, handler: EventHandler): Promise<void>;

    /**
     * Publishes an event with data.
     * @param event The event name to publish.
     * @param data The data to send with the event.
     */
    abstract publish(event: string, data: any): Promise<void>;
}

interface EventHandler {
    handle(message: any): void;
}

export default EventBus;
