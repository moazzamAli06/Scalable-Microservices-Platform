"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
exports.Resource = void 0;
const mongoose_1 = require("mongoose");
const resourceSchema = new mongoose_1.Schema({
    authorId: { type: mongoose_1.Schema.Types.ObjectId, ref: 'User', required: true },
    title: { type: String, required: true },
    description: { type: String, required: true },
    documentUrl: { type: String, required: true },
    documentType: { type: String, required: true },
    category: { type: mongoose_1.Schema.Types.ObjectId, ref: 'Category', required: true },
    phase: { type: mongoose_1.Schema.Types.ObjectId, ref: 'Phase', required: true },
    visibilityLevel: { type: String, required: true },
    isDeleted: { type: Boolean, default: false },
    createdAt: { type: Date, default: Date.now },
    modifiedAt: { type: Date },
    modifiedBy: { type: String },
});
exports.Resource = (0, mongoose_1.model)('Resource', resourceSchema);
