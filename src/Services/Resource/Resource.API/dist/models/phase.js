"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
exports.Phase = void 0;
const mongoose_1 = require("mongoose");
const phaseSchema = new mongoose_1.Schema({
    title: { type: String, required: true },
    isActive: { type: Boolean, default: true },
});
exports.Phase = (0, mongoose_1.model)('Phase', phaseSchema);
