const mongoose = require('mongoose');

const interestSchema = new mongoose.Schema({
  title: { type: String, required: true },
  isActive: { type: Boolean, default: true }
});

const Interest = mongoose.model('Interest', interestSchema);
module.exports = Interest;
