// src/services/ratingService.js
const Rating = require('../models/rating');
const RatingDTO = require('../dtos/ratingDTO');

class RatingService {
    async createRating(ratingDTO) {
        try {
            const newRating = new Rating(ratingDTO);
            return await newRating.save();
        } catch (error) {
            throw new Error('Error creating rating: ' + error.message);
        }
    }

    async getRatingById(id) {
        try {
            return await Rating.findById(id);
        } catch (error) {
            throw new Error('Error fetching rating: ' + error.message);
        }
    }

    async getRatingsByUser(userId) {
        try {
            return await Rating.find({ userId });
        } catch (error) {
            throw new Error('Error fetching ratings for user: ' + error.message);
        }
    }

    async getRatingsByResource(resourceId) {
        try {
            return await Rating.find({ resourceId });
        } catch (error) {
            throw new Error('Error fetching ratings for resource: ' + error.message);
        }
    }

    async updateRating(id, updateData) {
        try {
            return await Rating.findByIdAndUpdate(id, updateData, { new: true });
        } catch (error) {
            throw new Error('Error updating rating: ' + error.message);
        }
    }

    async deleteRating(id) {
        try {
            return await Rating.findByIdAndDelete(id);
        } catch (error) {
            throw new Error('Error deleting rating: ' + error.message);
        }
    }
}

module.exports = new RatingService();
