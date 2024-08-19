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
Object.defineProperty(exports, "__esModule", { value: true });
exports.ResourceController = void 0;
const resourceService_1 = require("../services/resourceService");
class ResourceController {
    constructor() {
        this.resourceService = new resourceService_1.ResourceService();
    }
    createResource(req, res) {
        return __awaiter(this, void 0, void 0, function* () {
            const resourceDto = req.body;
            const resource = yield this.resourceService.createResource(resourceDto);
            return res.status(201).json(resource);
        });
    }
    getResourceById(req, res) {
        return __awaiter(this, void 0, void 0, function* () {
            const { id } = req.params;
            const resource = yield this.resourceService.getResourceById(id);
            if (!resource)
                return res.status(404).json({ message: 'Resource not found' });
            return res.status(200).json(resource);
        });
    }
    getUserOwnedResourcesByResourceId(req, res) {
        return __awaiter(this, void 0, void 0, function* () {
            const { userId, resourceId } = req.params;
            const resource = yield this.resourceService.getUserOwnedResourcesByResourceId(userId, resourceId);
            if (!resource)
                return res.status(404).json({ message: 'Resource not found' });
            return res.status(200).json(resource);
        });
    }
    getUserOwnedResources(req, res) {
        return __awaiter(this, void 0, void 0, function* () {
            const { userId } = req.params;
            const resource = yield this.resourceService.getUserOwnedResources(userId);
            if (!resource)
                return res.status(404).json({ message: 'Resource not found' });
            return res.status(200).json(resource);
        });
    }
    getResourcesForUser(req, res) {
        return __awaiter(this, void 0, void 0, function* () {
            const { userId, interestIds } = req.params;
            if (typeof userId === 'string' && Array.isArray(interestIds)) {
                try {
                    const resources = yield yield this.resourceService.getResourcesForUser(userId, interestIds);
                    res.status(200).json(resources);
                }
                catch (error) {
                    res.status(500).json({ message: 'Error fetching resources' });
                }
            }
            else {
                res.status(400).json({ message: 'Invalid query parameters' });
            }
        });
    }
    updateResource(req, res) {
        return __awaiter(this, void 0, void 0, function* () {
            const { id } = req.params;
            const resourceDto = req.body;
            const resource = yield this.resourceService.updateResource(id, resourceDto);
            if (!resource)
                return res.status(404).json({ message: 'Resource not found' });
            return res.status(200).json(resource);
        });
    }
    deleteResource(req, res) {
        return __awaiter(this, void 0, void 0, function* () {
            const { id } = req.params;
            const resource = yield this.resourceService.deleteResource(id);
            if (!resource)
                return res.status(404).json({ message: 'Resource not found' });
            return res.status(204).send();
        });
    }
}
exports.ResourceController = ResourceController;
