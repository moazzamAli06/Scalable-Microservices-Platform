"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
exports.ResourceTag = void 0;
const mongoose_1 = require("mongoose");
const resourceTagSchema = new mongoose_1.Schema({
    interestId: { type: mongoose_1.Schema.Types.ObjectId, ref: 'Interest', required: true },
    resourceId: { type: mongoose_1.Schema.Types.ObjectId, ref: 'Resource', required: true },
});
exports.ResourceTag = (0, mongoose_1.model)('ResourceTag', resourceTagSchema);
