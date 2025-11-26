import { InterestService } from '../../services/insterestService'; // Ensure this is the correct import path
import { AddOrUpdateInterestIntegrationEvent } from '../events/AddOrUpdateInterestIntegrationEvent';
import mongoose from 'mongoose';
import { CreateInterestDTO } from '../../dtos/interestDto';

class AddOrUpdateInterestIntegrationEventHandler {
    private interestService: InterestService = new InterestService();

    async handle(event: AddOrUpdateInterestIntegrationEvent): Promise<void> {
        ////console.log(`Received event: ${JSON.stringify(event)}`);

        if (!event.Title) {
            console.error('Missing interest title in event');
            throw new Error('Interest information is incomplete: missing title');
        }

        ////console.log(`Handling event for interest: ${event.Title}, status: ${event.IsActive}`);

        try {
            let interestDTO: CreateInterestDTO;
            const interest = await this.interestService.getInterestByTitle(event.Title);

            if (!event.IsDelete) {
                interestDTO = new CreateInterestDTO(event.Title, event.IsActive);
                //console.log(`Interest DTO: ${JSON.stringify(interestDTO)}`);

                if (!interest) {
                    //console.log(`Creating new interest: ${event.Title}`);
                    await this.interestService.createInterest(interestDTO);
                } else {
                    //console.log(`Updating existing interest: ${event.Title}`);
                    await this.interestService.updateInterest(interest.id, interestDTO);
                }
            } else {
                if (interest) {
                    //console.log(`Deleting interest: ${event.Title}`);
                    await this.interestService.deleteInterest(interest.id);
                } else {
                    console.warn(`Interest not found for deletion: ${event.Title}`);
                }
            }
        } catch (error) {
            console.error('Error during add or update interest:', error);
            throw new Error('Error during add or update interest: ' + (error as Error).message);
        }
    }
}

export default new AddOrUpdateInterestIntegrationEventHandler();
