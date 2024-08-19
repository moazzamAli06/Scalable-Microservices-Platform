const mongoose = require('mongoose');

const applicationUserSchema = new mongoose.Schema({
  _id: {
        type: String, // Use String for UUIDs
        required: true,
    },
  email: { type: String, required: true, unique: true },
  isActive: { type: Boolean, default: true },
  isDeleted: { type: Boolean, default: false },
  createdAt: { type: Date, default: Date.now },
  modifiedAt: { type: Date },
  modifiedBy: { type: mongoose.Schema.Types.ObjectId, ref: 'User' }
});

const User = mongoose.model('User', applicationUserSchema);
module.exports = User;
