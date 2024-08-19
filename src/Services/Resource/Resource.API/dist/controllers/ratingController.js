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
exports.RatingController = void 0;
const ratingService_1 = require("../services/ratingService");
class RatingController {
    constructor() {
        this.ratingService = new ratingService_1.RatingService();
    }
    createRating(req, res) {
        return __awaiter(this, void 0, void 0, function* () {
            const ratingDto = req.body;
            const rating = yield this.ratingService.createRating(ratingDto);
            return res.status(201).json(rating);
        });
    }
    getRatingByUserAndResource(req, res) {
        return __awaiter(this, void 0, void 0, function* () {
            const { userId, resourceId } = req.params;
            const rating = yield this.ratingService.getRatingByUserAndResource(userId, resourceId);
            if (!rating)
                return res.status(404).json({ message: 'Rating not found' });
            return res.status(200).json(rating);
        });
    }
    deleteRating(req, res) {
        return __awaiter(this, void 0, void 0, function* () {
            const { id } = req.params;
            const rating = yield this.ratingService.deleteRating(id);
            if (!rating)
                return res.status(404).json({ message: 'Rating not found' });
            return res.status(204).send();
        });
    }
}
exports.RatingController = RatingController;
