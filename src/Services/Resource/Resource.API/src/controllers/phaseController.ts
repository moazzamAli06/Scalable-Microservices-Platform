import { Request, Response } from 'express';
import { PhaseService } from '../services/phaseService';
import { CreatePhaseDTO, UpdatePhaseDTO } from '../dtos/phaseDto';

export class PhaseController {
    private phaseService: PhaseService = new PhaseService();

    async createPhase(req: Request, res: Response): Promise<Response> {
        const phaseDto: CreatePhaseDTO = req.body;
        const phase = await this.phaseService.createPhase(phaseDto);
        return res.status(201).json(phase);
    }

    async getPhaseById(req: Request, res: Response): Promise<Response> {
        const { id } = req.params;
        const phase = await this.phaseService.getPhaseById(id);
        if (!phase) return res.status(404).json({ message: 'Phase not found' });
        return res.status(200).json(phase);
    }

    async getPhases(req: Request, res: Response): Promise<Response> {
        const phase = await this.phaseService.getPhases();
        if (!phase) return res.status(404).json({ message: 'Phase not found' });
        return res.status(200).json(phase);
    }

    async updatePhase(req: Request, res: Response): Promise<Response> {
        const { id } = req.params;
        const phaseDto: UpdatePhaseDTO = req.body;
        const phase = await this.phaseService.updatePhase(id, phaseDto);
        if (!phase) return res.status(404).json({ message: 'Phase not found' });
        return res.status(200).json(phase);
    }

    async deletePhase(req: Request, res: Response): Promise<Response> {
        const { id } = req.params;
        const phase = await this.phaseService.deletePhase(id);
        if (!phase) return res.status(404).json({ message: 'Phase not found' });
        return res.status(204).send();
    }
}
