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
exports.InterestService = void 0;
const interest_1 = require("../models/interest");
class InterestService {
    createInterest(interestDto) {
        return __awaiter(this, void 0, void 0, function* () {
            const interest = new interest_1.Interest(interestDto);
            return interest.save();
        });
    }
    getInterestById(id) {
        return __awaiter(this, void 0, void 0, function* () {
            return interest_1.Interest.findById(id).exec();
        });
    }
    getInterests() {
        return __awaiter(this, void 0, void 0, function* () {
            return interest_1.Interest.find().exec();
        });
    }
    updateInterest(id, interestDto) {
        return __awaiter(this, void 0, void 0, function* () {
            return interest_1.Interest.findByIdAndUpdate(id, interestDto, { new: true }).exec();
        });
    }
    deleteInterest(id) {
        return __awaiter(this, void 0, void 0, function* () {
            return interest_1.Interest.findByIdAndDelete(id).exec();
        });
    }
}
exports.InterestService = InterestService;
