import { Resource, IResource } from '../models/resource';
import { CreateResourceDTO, UpdateResourceDTO } from '../dtos/resourceDto';
import { ResourceTag } from '../models/resourceTag';
import logger from '../config/logger';

export class ResourceService {
    async createResource(resourceDto: CreateResourceDTO): Promise<IResource> {
        const resource = new Resource(resourceDto);
        return resource.save();
    }

    async getResourceById(id: string): Promise<IResource | null> {
        return Resource.findById(id).exec();
    }

    async getUserOwnedResourcesByResourceId(userId: string, resourceId: string): Promise<IResource[] | null> {
        return Resource.find({ authorId: userId, _id: resourceId }).exec();
    }
    async getUserOwnedResources(userId: string): Promise<IResource[] | null> {
        return Resource.find({ authorId: userId }).exec();
    }
    async getResourcesForUser(userId: string, interestIds: string[]): Promise<IResource[] | null> {
        try {
            // Find resource IDs associated with the given interest IDs
            const resourceTags = await ResourceTag.find({ interestId: { $in: interestIds } }).exec();
            const resourceIds = resourceTags.map(tag => tag.resourceId);

            // Find resources by the resource IDs and filter by the userId
            const resources = await Resource.find({ _id: { $in: resourceIds }, authorId: userId }).exec();

            return resources;
        } catch (error) {
            logger.error('Error fetching resources for user:', error);
            console.error('Error fetching resources for user:', error);
            return null;
        }
    }
    async updateResource(id: string, resourceDto: UpdateResourceDTO): Promise<IResource | null> {
        return Resource.findByIdAndUpdate(id, resourceDto, { new: true }).exec();
    }

    async deleteResource(id: string): Promise<IResource | null> {
        return Resource.findByIdAndDelete(id).exec();
    }
}
