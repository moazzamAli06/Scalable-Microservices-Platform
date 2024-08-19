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
exports.InterestController = void 0;
const insterestService_1 = require("../services/insterestService");
class InterestController {
    constructor() {
        this.interestService = new insterestService_1.InterestService();
    }
    createInterest(req, res) {
        return __awaiter(this, void 0, void 0, function* () {
            const interestDto = req.body;
            const interest = yield this.interestService.createInterest(interestDto);
            return res.status(201).json(interest);
        });
    }
    getInterestById(req, res) {
        return __awaiter(this, void 0, void 0, function* () {
            const { id } = req.params;
            const interest = yield this.interestService.getInterestById(id);
            if (!interest)
                return res.status(404).json({ message: 'Interest not found' });
            return res.status(200).json(interest);
        });
    }
    getInterests(req, res) {
        return __awaiter(this, void 0, void 0, function* () {
            const interest = yield this.interestService.getInterests();
            if (!interest)
                return res.status(404).json({ message: 'Interest not found' });
            return res.status(200).json(interest);
        });
    }
    updateInterest(req, res) {
        return __awaiter(this, void 0, void 0, function* () {
            const { id } = req.params;
            const interestDto = req.body;
            const interest = yield this.interestService.updateInterest(id, interestDto);
            if (!interest)
                return res.status(404).json({ message: 'Interest not found' });
            return res.status(200).json(interest);
        });
    }
    deleteInterest(req, res) {
        return __awaiter(this, void 0, void 0, function* () {
            const { id } = req.params;
            const interest = yield this.interestService.deleteInterest(id);
            if (!interest)
                return res.status(404).json({ message: 'Interest not found' });
            return res.status(204).send();
        });
    }
}
exports.InterestController = InterestController;
