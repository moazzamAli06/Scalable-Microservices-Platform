import { ResourceTag, IResourceTag } from '../models/resourceTag';
import { CreateResourceTagDTO } from '../dtos/resourceTagDto';

export class ResourceTagService {
    async createResourceTag(resourceTagDto: CreateResourceTagDTO): Promise<IResourceTag> {
        const resourceTag = new ResourceTag(resourceTagDto);
        return resourceTag.save();
    }

    async getResourceTagById(id: string): Promise<IResourceTag | null> {
        return ResourceTag.findById(id).exec();
    }

    async deleteResourceTag(id: string): Promise<IResourceTag | null> {
        return ResourceTag.findByIdAndDelete(id).exec();
    }
}
