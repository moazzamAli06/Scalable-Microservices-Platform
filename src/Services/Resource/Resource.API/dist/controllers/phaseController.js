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
exports.PhaseController = void 0;
const phaseService_1 = require("../services/phaseService");
class PhaseController {
    constructor() {
        this.phaseService = new phaseService_1.PhaseService();
    }
    createPhase(req, res) {
        return __awaiter(this, void 0, void 0, function* () {
            const phaseDto = req.body;
            const phase = yield this.phaseService.createPhase(phaseDto);
            return res.status(201).json(phase);
        });
    }
    getPhaseById(req, res) {
        return __awaiter(this, void 0, void 0, function* () {
            const { id } = req.params;
            const phase = yield this.phaseService.getPhaseById(id);
            if (!phase)
                return res.status(404).json({ message: 'Phase not found' });
            return res.status(200).json(phase);
        });
    }
    getPhases(req, res) {
        return __awaiter(this, void 0, void 0, function* () {
            const phase = yield this.phaseService.getPhases();
            if (!phase)
                return res.status(404).json({ message: 'Phase not found' });
            return res.status(200).json(phase);
        });
    }
    updatePhase(req, res) {
        return __awaiter(this, void 0, void 0, function* () {
            const { id } = req.params;
            const phaseDto = req.body;
            const phase = yield this.phaseService.updatePhase(id, phaseDto);
            if (!phase)
                return res.status(404).json({ message: 'Phase not found' });
            return res.status(200).json(phase);
        });
    }
    deletePhase(req, res) {
        return __awaiter(this, void 0, void 0, function* () {
            const { id } = req.params;
            const phase = yield this.phaseService.deletePhase(id);
            if (!phase)
                return res.status(404).json({ message: 'Phase not found' });
            return res.status(204).send();
        });
    }
}
exports.PhaseController = PhaseController;
