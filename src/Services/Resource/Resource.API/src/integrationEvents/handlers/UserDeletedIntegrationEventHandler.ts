import { UserService } from '../../services/userService';
import { UserDeletedIntegrationEvent } from '../events/UserDeletedIntegrationEvent';

class UserDeletedIntegrationEventHandler {
    private userService: UserService = new UserService();

    async handle(event: UserDeletedIntegrationEvent): Promise<void> {
        if (!event.UserId) {
            console.error('Missing user information in event:', event.Id);
            throw new Error('User information is incomplete in the event data');
        }

        try {
            const user = await this.userService.getUserById(event.UserId);
            if (user) {
                await this.userService.deleteUser(event.UserId);
                console.log(`User ${event.UserId} deleted successfully in Resource service`);
            } else {
                console.warn(`User ${event.UserId} not found in Resource service`);
            }
        } catch (error) {
            console.error('Error deleting user during eventual consistency:', error);
            throw new Error('Error deleting user during eventual consistency: ' + (error as Error).message);
        }
    }
}

export default new UserDeletedIntegrationEventHandler();

