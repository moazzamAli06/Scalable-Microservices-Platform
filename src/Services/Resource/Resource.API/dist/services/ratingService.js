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
exports.RatingService = void 0;
const rating_1 = require("../models/rating");
class RatingService {
    createRating(ratingDto) {
        return __awaiter(this, void 0, void 0, function* () {
            const rating = new rating_1.Rating(ratingDto);
            return rating.save();
        });
    }
    getRatingByUserAndResource(userId, resourceId) {
        return __awaiter(this, void 0, void 0, function* () {
            return rating_1.Rating.findOne({ userId, resourceId }).exec();
        });
    }
    deleteRating(id) {
        return __awaiter(this, void 0, void 0, function* () {
            return rating_1.Rating.findByIdAndDelete(id).exec();
        });
    }
}
exports.RatingService = RatingService;
