const mongoose = require('mongoose');

const resourceSchema = new mongoose.Schema({
  authorId: { type: mongoose.Schema.Types.ObjectId, ref: 'User', required: true },
  title: { type: String, required: true },
  description: { type: String },
  documentUrl: { type: String },
  documentType: { type: String },
  category: { type: mongoose.Schema.Types.ObjectId, ref: 'Category' },
  phase: { type: mongoose.Schema.Types.ObjectId, ref: 'Phase' },
    visibilityLevel: { type: String, enum: ['Free', 'Premium'], default: 'Free' },
  isDeleted: { type: Boolean, default: false },
  createdAt: { type: Date, default: Date.now },
  modifiedAt: { type: Date },
  modifiedBy: { type: mongoose.Schema.Types.ObjectId, ref: 'User' }
});

const Resource = mongoose.model('Resource', resourceSchema);
module.exports = Resource;
