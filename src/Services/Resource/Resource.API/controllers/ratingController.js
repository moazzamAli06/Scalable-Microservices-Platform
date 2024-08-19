const RatingService = require('../services/ratingService'); // Import the RatingService

class RatingController {
    async createRating(req, res) {
        const { userId, resourceId, rating } = req.body;

        try {
            const ratingDTO = {
                userId,
                resourceId,
                rating,
                createdAt: new Date()
            };

            const newRating = await RatingService.createRating(ratingDTO);
            res.status(201).json(newRating);
        } catch (error) {
            res.status(500).json({ message: error.message });
        }
    }

    async getRating(req, res) {
        const { id } = req.params;

        try {
            const rating = await RatingService.getRatingById(id);
            if (!rating) {
                return res.status(404).json({ message: 'Rating not found' });
            }
            res.status(200).json(rating);
        } catch (error) {
            res.status(500).json({ message: error.message });
        }
    }

    async getRatingsByUser(req, res) {
        const { userId } = req.params;

        try {
            const ratings = await RatingService.getRatingsByUser(userId);
            res.status(200).json(ratings);
        } catch (error) {
            res.status(500).json({ message: error.message });
        }
    }

    async getRatingsByResource(req, res) {
        const { resourceId } = req.params;

        try {
            const ratings = await RatingService.getRatingsByResource(resourceId);
            res.status(200).json(ratings);
        } catch (error) {
            res.status(500).json({ message: error.message });
        }
    }

    async updateRating(req, res) {
        const { id } = req.params;
        const updateData = req.body;

        try {
            const updatedRating = await RatingService.updateRating(id, updateData);
            if (!updatedRating) {
                return res.status(404).json({ message: 'Rating not found' });
            }
            res.status(200).json(updatedRating);
        } catch (error) {
            res.status(500).json({ message: error.message });
        }
    }

    async deleteRating(req, res) {
        const { id } = req.params;

        try {
            const deletedRating = await RatingService.deleteRating(id);
            if (!deletedRating) {
                return res.status(404).json({ message: 'Rating not found' });
            }
            res.status(200).json({ message: 'Rating deleted successfully' });
        } catch (error) {
            res.status(500).json({ message: error.message });
        }
    }
}

module.exports = new RatingController();
