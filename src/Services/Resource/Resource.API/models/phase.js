const mongoose = require('mongoose');

const phaseSchema = new mongoose.Schema({
  title: { type: String, required: true },
  isActive: { type: Boolean, default: true }
});

const Phase = mongoose.model('Phase', phaseSchema);
module.exports = Phase;
