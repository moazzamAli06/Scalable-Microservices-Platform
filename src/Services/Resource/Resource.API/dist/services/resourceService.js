"use strict";
var __awaiter = (this && this.__awaiter) || function (thisArg, _arguments, P, generator) {
    function adopt(value) { return value instanceof P ? value : new P(function (resolve) { resolve(value); }); }
    return new (P || (P = Promise))(function (resolve, reject) {
        function fulfilled(value) { try { step(generator.next(value)); } catch (e) { reject(e); } }
        function rejected(value) { try { step(generator["throw"](value)); } catch (e) { reject(e); } }
        function step(result) { result.done ? resolve(result.value) : adopt(result.value).then(fulfilled, rejected); }
        step((generator = generator.apply(thisArg, _arguments || [])).next());
    });
};
var __importDefault = (this && this.__importDefault) || function (mod) {
    return (mod && mod.__esModule) ? mod : { "default": mod };
};
Object.defineProperty(exports, "__esModule", { value: true });
exports.ResourceService = void 0;
const resource_1 = require("../models/resource");
const resourceTag_1 = require("../models/resourceTag");
const logger_1 = __importDefault(require("../config/logger"));
class ResourceService {
    createResource(resourceDto) {
        return __awaiter(this, void 0, void 0, function* () {
            const resource = new resource_1.Resource(resourceDto);
            return resource.save();
        });
    }
    getResourceById(id) {
        return __awaiter(this, void 0, void 0, function* () {
            return resource_1.Resource.findById(id).exec();
        });
    }
    getUserOwnedResourcesByResourceId(userId, resourceId) {
        return __awaiter(this, void 0, void 0, function* () {
            return resource_1.Resource.find({ authorId: userId, _id: resourceId }).exec();
        });
    }
    getUserOwnedResources(userId) {
        return __awaiter(this, void 0, void 0, function* () {
            return resource_1.Resource.find({ authorId: userId }).exec();
        });
    }
    getResourcesForUser(userId, interestIds) {
        return __awaiter(this, void 0, void 0, function* () {
            try {
                // Find resource IDs associated with the given interest IDs
                const resourceTags = yield resourceTag_1.ResourceTag.find({ interestId: { $in: interestIds } }).exec();
                const resourceIds = resourceTags.map(tag => tag.resourceId);
                // Find resources by the resource IDs and filter by the userId
                const resources = yield resource_1.Resource.find({ _id: { $in: resourceIds }, authorId: userId }).exec();
                return resources;
            }
            catch (error) {
                logger_1.default.error('Error fetching resources for user:', error);
                console.error('Error fetching resources for user:', error);
                return null;
            }
        });
    }
    updateResource(id, resourceDto) {
        return __awaiter(this, void 0, void 0, function* () {
            return resource_1.Resource.findByIdAndUpdate(id, resourceDto, { new: true }).exec();
        });
    }
    deleteResource(id) {
        return __awaiter(this, void 0, void 0, function* () {
            return resource_1.Resource.findByIdAndDelete(id).exec();
        });
    }
}
exports.ResourceService = ResourceService;
