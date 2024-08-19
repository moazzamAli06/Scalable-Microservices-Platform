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
exports.DownloadController = void 0;
const downloadHistoryService_1 = require("../services/downloadHistoryService");
class DownloadController {
    constructor() {
        this.downloadService = new downloadHistoryService_1.DownloadService();
    }
    createDownload(req, res) {
        return __awaiter(this, void 0, void 0, function* () {
            const downloadDto = req.body;
            const download = yield this.downloadService.createDownload(downloadDto);
            return res.status(201).json(download);
        });
    }
    getDownloadByUserAndResource(req, res) {
        return __awaiter(this, void 0, void 0, function* () {
            const { userId, resourceId } = req.params;
            const download = yield this.downloadService.getDownloadByUserAndResource(userId, resourceId);
            if (!download)
                return res.status(404).json({ message: 'Download not found' });
            return res.status(200).json(download);
        });
    }
    deleteDownload(req, res) {
        return __awaiter(this, void 0, void 0, function* () {
            const { id } = req.params;
            const download = yield this.downloadService.deleteDownload(id);
            if (!download)
                return res.status(404).json({ message: 'Download not found' });
            return res.status(204).send();
        });
    }
}
exports.DownloadController = DownloadController;
