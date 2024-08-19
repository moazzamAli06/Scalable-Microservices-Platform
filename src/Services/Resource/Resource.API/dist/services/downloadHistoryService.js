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
exports.DownloadService = void 0;
const downloadHistory_1 = require("../models/downloadHistory");
class DownloadService {
    createDownload(downloadDto) {
        return __awaiter(this, void 0, void 0, function* () {
            const download = new downloadHistory_1.Download(downloadDto);
            return download.save();
        });
    }
    getDownloadByUserAndResource(userId, resourceId) {
        return __awaiter(this, void 0, void 0, function* () {
            return downloadHistory_1.Download.findOne({ userId, resourceId }).exec();
        });
    }
    deleteDownload(id) {
        return __awaiter(this, void 0, void 0, function* () {
            return downloadHistory_1.Download.findByIdAndDelete(id).exec();
        });
    }
}
exports.DownloadService = DownloadService;
