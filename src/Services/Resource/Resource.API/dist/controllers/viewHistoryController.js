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
exports.HistoryController = void 0;
const viewHistoryService_1 = require("../services/viewHistoryService");
class HistoryController {
    constructor() {
        this.historyService = new viewHistoryService_1.HistoryService();
    }
    createHistory(req, res) {
        return __awaiter(this, void 0, void 0, function* () {
            const historyDto = req.body;
            const history = yield this.historyService.createHistory(historyDto);
            return res.status(201).json(history);
        });
    }
    getHistoryByUserAndResource(req, res) {
        return __awaiter(this, void 0, void 0, function* () {
            const { userId, resourceId } = req.params;
            const history = yield this.historyService.getHistoryByUserAndResource(userId, resourceId);
            if (!history)
                return res.status(404).json({ message: 'History not found' });
            return res.status(200).json(history);
        });
    }
    deleteHistory(req, res) {
        return __awaiter(this, void 0, void 0, function* () {
            const { id } = req.params;
            const history = yield this.historyService.deleteHistory(id);
            if (!history)
                return res.status(404).json({ message: 'History not found' });
            return res.status(204).send();
        });
    }
}
exports.HistoryController = HistoryController;
