import { UserService } from '../../services/userService'; // Ensure this is the correct import path
import { CreateUserDTO } from '../../dtos/userDto'; // Ensure this is the correct import path
import { IdentityUserOnboardedIntegrationEvent } from '../events/IdentityUserOnboardedIntegrationEvent';
import mongoose from 'mongoose';

class IdentityUserOnboardedIntegrationEventHandler {
    private userService: UserService = new UserService();
    async handle(event: IdentityUserOnboardedIntegrationEvent): Promise<void> {
        //console.log(event);
        
        if (!event.Id || !event.Email) {
            console.error('Missing user information in event:', event.Id);
            throw new Error('User information is incomplete in the event data');
        }

        //console.log(`Handling event for user: ${event.UserId}, email: ${event.Email}`);

        try {
            const userDTO = new CreateUserDTO(
                event.UserId,
                event.Email,
                true,
                false,
                new Date(),
                new Date(),
                event.UserId
            );

            //console.log(userDTO);

            const user = await this.userService.getUserById(event.UserId);
            if (!user) {
                await this.userService.createUser(userDTO);
            }
        } catch (error) {
            throw new Error('Error creating user during eventual consistency: ' + (error as Error).message);
        }
    }
}

export default new IdentityUserOnboardedIntegrationEventHandler();
