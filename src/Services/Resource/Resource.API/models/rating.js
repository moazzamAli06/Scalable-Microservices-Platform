const mongoose = require('mongoose');

const RatingSchema = new mongoose.Schema({
    userId: {
        type: String, // or ObjectId if using ObjectId for User
        required: true
    },
    resourceId: {
        type: String, // or ObjectId if using ObjectId for Resource
        required: true
    },
    rating: {
        type: Number,
        required: true,
        min: 1,
        max: 5
    },
    createdAt: {
        type: Date,
        default: Date.now
    },
    modifiedAt: {
        type: Date,
        default: Date.now
    }
});

const Rating = mongoose.model('Rating', RatingSchema);

module.exports = Rating;