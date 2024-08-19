import { Request, Response } from 'express';
import { HistoryService } from '../services/viewHistoryService';
import { CreateHistoryDTO } from '../dtos/viewHistoryDto';

export class HistoryController {
    private historyService: HistoryService = new HistoryService();

    async createHistory(req: Request, res: Response): Promise<Response> {
        const historyDto: CreateHistoryDTO = req.body;
        const history = await this.historyService.createHistory(historyDto);
        return res.status(201).json(history);
    }

    async getHistoryByUserAndResource(req: Request, res: Response): Promise<Response> {
        const { userId, resourceId } = req.params;
        const history = await this.historyService.getHistoryByUserAndResource(userId, resourceId);
        if (!history) return res.status(404).json({ message: 'History not found' });
        return res.status(200).json(history);
    }

    async deleteHistory(req: Request, res: Response): Promise<Response> {
        const { id } = req.params;
        const history = await this.historyService.deleteHistory(id);
        if (!history) return res.status(404).json({ message: 'History not found' });
        return res.status(204).send();
    }
}
