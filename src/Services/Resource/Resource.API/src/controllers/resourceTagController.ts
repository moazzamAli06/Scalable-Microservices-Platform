import { Request, Response } from 'express';
import { ResourceTagService } from '../services/resourceTagService';
import { CreateResourceTagDTO } from '../dtos/resourceTagDto';

export class ResourceTagController {
  private resourceTagService: ResourceTagService = new ResourceTagService();

  async createResourceTag(req: Request, res: Response): Promise<Response> {
    const resourceTagDto: CreateResourceTagDTO = req.body;
    const resourceTag = await this.resourceTagService.createResourceTag(resourceTagDto);
    return res.status(201).json(resourceTag);
  }

  async getResourceTagById(req: Request, res: Response): Promise<Response> {
    const { id } = req.params;
    const resourceTag = await this.resourceTagService.getResourceTagById(id);
    if (!resourceTag) return res.status(404).json({ message: 'ResourceTag not found' });
    return res.status(200).json(resourceTag);
  }

  async deleteResourceTag(req: Request, res: Response): Promise<Response> {
    const { id } = req.params;
    const resourceTag = await this.resourceTagService.deleteResourceTag(id);
    if (!resourceTag) return res.status(404).json({ message: 'ResourceTag not found' });
    return res.status(204).send();
  }
}
