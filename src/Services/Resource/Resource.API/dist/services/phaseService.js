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
exports.PhaseService = void 0;
const phase_1 = require("../models/phase");
class PhaseService {
    createPhase(phaseDto) {
        return __awaiter(this, void 0, void 0, function* () {
            const phase = new phase_1.Phase(phaseDto);
            return phase.save();
        });
    }
    getPhaseById(id) {
        return __awaiter(this, void 0, void 0, function* () {
            return phase_1.Phase.findById(id).exec();
        });
    }
    getPhases() {
        return __awaiter(this, void 0, void 0, function* () {
            return phase_1.Phase.find().exec();
        });
    }
    updatePhase(id, phaseDto) {
        return __awaiter(this, void 0, void 0, function* () {
            return phase_1.Phase.findByIdAndUpdate(id, phaseDto, { new: true }).exec();
        });
    }
    deletePhase(id) {
        return __awaiter(this, void 0, void 0, function* () {
            return phase_1.Phase.findByIdAndDelete(id).exec();
        });
    }
}
exports.PhaseService = PhaseService;
