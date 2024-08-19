import { Request, Response } from 'express';
import { ResourceService } from '../services/resourceService';
import { CreateResourceDTO, UpdateResourceDTO } from '../dtos/resourceDto';

export class ResourceController {
    private resourceService: ResourceService = new ResourceService();

    async createResource(req: Request, res: Response): Promise<Response> {
        const resourceDto: CreateResourceDTO = req.body;
        const resource = await this.resourceService.createResource(resourceDto);
        return res.status(201).json(resource);
    }

    async getResourceById(req: Request, res: Response): Promise<Response> {
        const { id } = req.params;
        const resource = await this.resourceService.getResourceById(id);
        if (!resource) return res.status(404).json({ message: 'Resource not found' });
        return res.status(200).json(resource);
    }

    async getUserOwnedResourcesByResourceId(req: Request, res: Response): Promise<Response> {
        const { userId, resourceId } = req.params;
        const resource = await this.resourceService.getUserOwnedResourcesByResourceId(userId, resourceId);
        if (!resource) return res.status(404).json({ message: 'Resource not found' });
        return res.status(200).json(resource);
    }

    async getUserOwnedResources(req: Request, res: Response): Promise<Response> {
        const { userId } = req.params;
        const resource = await this.resourceService.getUserOwnedResources(userId);
        if (!resource) return res.status(404).json({ message: 'Resource not found' });
        return res.status(200).json(resource);
    }

    async getResourcesForUser(req: Request, res: Response): Promise<Response> {
        const { userId, interestIds } = req.params;
        if (typeof userId === 'string' && Array.isArray(interestIds)) {
            try {
                const resources = await await this.resourceService.getResourcesForUser(userId, interestIds);
                res.status(200).json(resources);
            } catch (error) {
                res.status(500).json({ message: 'Error fetching resources' });
            }
        } else {
            res.status(400).json({ message: 'Invalid query parameters' });
        }
    }

    async updateResource(req: Request, res: Response): Promise<Response> {
        const { id } = req.params;
        const resourceDto: UpdateResourceDTO = req.body;
        const resource = await this.resourceService.updateResource(id, resourceDto);
        if (!resource) return res.status(404).json({ message: 'Resource not found' });
        return res.status(200).json(resource);
    }

    async deleteResource(req: Request, res: Response): Promise<Response> {
        const { id } = req.params;
        const resource = await this.resourceService.deleteResource(id);
        if (!resource) return res.status(404).json({ message: 'Resource not found' });
        return res.status(204).send();
    }
}
