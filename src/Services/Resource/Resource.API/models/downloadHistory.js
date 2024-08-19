const mongoose = require('mongoose');

const downloadSchema = new mongoose.Schema({
  userId: { type: mongoose.Schema.Types.ObjectId, ref: 'User', required: true },
  resourceId: { type: mongoose.Schema.Types.ObjectId, ref: 'Resource', required: true },
  createdAt: { type: Date, default: Date.now }
});

const Download = mongoose.model('DownloadHistory', downloadSchema);
module.exports = Download;
