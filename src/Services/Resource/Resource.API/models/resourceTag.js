const mongoose = require('mongoose');

const resourceTagSchema = new mongoose.Schema({
    interestId: { type: mongoose.Schema.Types.ObjectId, ref: 'Interest', required: true },
    resourceId: { type: mongoose.Schema.Types.ObjectId, ref: 'Resource', required: true }
});

const ResourceTag = mongoose.model('ResourceTag', resourceTagSchema);
module.exports = ResourceTag;
