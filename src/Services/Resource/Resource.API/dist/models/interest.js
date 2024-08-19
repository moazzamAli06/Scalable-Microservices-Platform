"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
exports.Interest = void 0;
const mongoose_1 = require("mongoose");
const interestSchema = new mongoose_1.Schema({
    title: { type: String, required: true },
    isActive: { type: Boolean, default: true },
});
exports.Interest = (0, mongoose_1.model)('Interest', interestSchema);
