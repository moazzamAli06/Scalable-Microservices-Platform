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
exports.HistoryService = void 0;
const viewHistory_1 = require("../models/viewHistory");
class HistoryService {
    createHistory(historyDto) {
        return __awaiter(this, void 0, void 0, function* () {
            const history = new viewHistory_1.History(historyDto);
            return history.save();
        });
    }
    getHistoryByUserAndResource(userId, resourceId) {
        return __awaiter(this, void 0, void 0, function* () {
            return viewHistory_1.History.findOne({ userId, resourceId }).exec();
        });
    }
    deleteHistory(id) {
        return __awaiter(this, void 0, void 0, function* () {
            return viewHistory_1.History.findByIdAndDelete(id).exec();
        });
    }
}
exports.HistoryService = HistoryService;
