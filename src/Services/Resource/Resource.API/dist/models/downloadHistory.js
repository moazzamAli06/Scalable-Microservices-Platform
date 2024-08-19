"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
exports.Download = void 0;
const mongoose_1 = require("mongoose");
const downloadSchema = new mongoose_1.Schema({
    userId: { type: mongoose_1.Schema.Types.ObjectId, ref: 'User', required: true },
    resourceId: { type: mongoose_1.Schema.Types.ObjectId, ref: 'Resource', required: true },
    createdAt: { type: Date, default: Date.now },
});
exports.Download = (0, mongoose_1.model)('DownloadHistory', downloadSchema);
