import { Request, Response } from 'express';
import { InterestService } from '../services/insterestService';
import { CreateInterestDTO, UpdateInterestDTO } from '../dtos/interestDto';

export class InterestController {
    private interestService: InterestService = new InterestService();

    async createInterest(req: Request, res: Response): Promise<Response> {
        const interestDto: CreateInterestDTO = req.body;
        const interest = await this.interestService.createInterest(interestDto);
        return res.status(201).json(interest);
    }

    async getInterestById(req: Request, res: Response): Promise<Response> {
        const { id } = req.params;
        const interest = await this.interestService.getInterestById(id);
        if (!interest) return res.status(404).json({ message: 'Interest not found' });
        return res.status(200).json(interest);
    }

    async getInterests(req: Request, res: Response): Promise<Response> {
        const interest = await this.interestService.getInterests();
        if (!interest) return res.status(404).json({ message: 'Interest not found' });
        return res.status(200).json(interest);
    }

    async updateInterest(req: Request, res: Response): Promise<Response> {
        const { id } = req.params;
        const interestDto: UpdateInterestDTO = req.body;
        const interest = await this.interestService.updateInterest(id, interestDto);
        if (!interest) return res.status(404).json({ message: 'Interest not found' });
        return res.status(200).json(interest);
    }

    async deleteInterest(req: Request, res: Response): Promise<Response> {
        const { id } = req.params;
        const interest = await this.interestService.deleteInterest(id);
        if (!interest) return res.status(404).json({ message: 'Interest not found' });
        return res.status(204).send();
    }
}
