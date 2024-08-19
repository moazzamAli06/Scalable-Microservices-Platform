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
exports.ResourceTagController = void 0;
const resourceTagService_1 = require("../services/resourceTagService");
class ResourceTagController {
    constructor() {
        this.resourceTagService = new resourceTagService_1.ResourceTagService();
    }
    createResourceTag(req, res) {
        return __awaiter(this, void 0, void 0, function* () {
            const resourceTagDto = req.body;
            const resourceTag = yield this.resourceTagService.createResourceTag(resourceTagDto);
            return res.status(201).json(resourceTag);
        });
    }
    getResourceTagById(req, res) {
        return __awaiter(this, void 0, void 0, function* () {
            const { id } = req.params;
            const resourceTag = yield this.resourceTagService.getResourceTagById(id);
            if (!resourceTag)
                return res.status(404).json({ message: 'ResourceTag not found' });
            return res.status(200).json(resourceTag);
        });
    }
    deleteResourceTag(req, res) {
        return __awaiter(this, void 0, void 0, function* () {
            const { id } = req.params;
            const resourceTag = yield this.resourceTagService.deleteResourceTag(id);
            if (!resourceTag)
                return res.status(404).json({ message: 'ResourceTag not found' });
            return res.status(204).send();
        });
    }
}
exports.ResourceTagController = ResourceTagController;
