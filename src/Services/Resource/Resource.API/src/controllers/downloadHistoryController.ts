import { Request, Response } from 'express';
import { DownloadService } from '../services/downloadHistoryService';
import { CreateDownloadDTO } from '../dtos/downloadHistoryDto';

export class DownloadController {
    private downloadService: DownloadService = new DownloadService();

    async createDownload(req: Request, res: Response): Promise<Response> {
        const downloadDto: CreateDownloadDTO = req.body;
        const download = await this.downloadService.createDownload(downloadDto);
        return res.status(201).json(download);
    }

    async getDownloadByUserAndResource(req: Request, res: Response): Promise<Response> {
        const { userId, resourceId } = req.params;
        const download = await this.downloadService.getDownloadByUserAndResource(userId, resourceId);
        if (!download) return res.status(404).json({ message: 'Download not found' });
        return res.status(200).json(download);
    }

    async deleteDownload(req: Request, res: Response): Promise<Response> {
        const { id } = req.params;
        const download = await this.downloadService.deleteDownload(id);
        if (!download) return res.status(404).json({ message: 'Download not found' });
        return res.status(204).send();
    }
}
