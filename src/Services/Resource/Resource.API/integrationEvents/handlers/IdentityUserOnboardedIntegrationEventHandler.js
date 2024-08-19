const UserService = require('../../services/userService');
const UserDTO = require('../../dtos/userDTO');
const mongoose = require('mongoose');
const IdentityUserOnboardedIntegrationEvent = require('../events/IdentityUserOnboardedIntegrationEvent');
class IdentityUserOnboardedIntegrationEventHandler {
    async handle(event) {
        console.log(event);

        if (!event.Id || !event.Email) {
            console.error('Missing user information in event:', event.Id);
            throw new Error('User information is incomplete in the event data');
        }
        console.log(`Handling event for user: ${event.UserId}, username: ${event.Email}`);
        try {
            //const userId = new mongoose.Types.ObjectId(event.UserId); // Ensure id is converted to ObjectId

            const userDTO = new UserDTO(
                event.UserId,
                event.Email,
                new Date(),
                new Date(),
                true,
                false,
                event.UserId
            );
            console.log(userDTO);
            const user = await UserService.getUserById(event.UserId);
            if (!user)
                await UserService.createUser(userDTO);
        } catch (error) {
            throw new Error('Error creating user during eventual consistency: ' + error.message);
        }
    }
}

module.exports = new IdentityUserOnboardedIntegrationEventHandler();
