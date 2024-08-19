const express = require('express');
const router = express.Router();
const RatingController = require('../controllers/ratingController');

// Route to create a new rating
/**
 * @swagger
 * /api/ratings:
 *   post:
 *     summary: Create a new rating
 *     tags: [Ratings]
 *     requestBody:
 *       required: true
 *       content:
 *         application/json:
 *           schema:
 *             type: object
 *             properties:
 *               userId:
 *                 type: string
 *               resourceId:
 *                 type: string
 *               rating:
 *                 type: number
 *                 minimum: 1
 *                 maximum: 5
 *     responses:
 *       201:
 *         description: Rating created successfully
 *       500:
 *         description: Internal server error
 */
router.post('/ratings', RatingController.createRating);

// Route to get a rating by ID
/**
 * @swagger
 * /api/ratings/{id}:
 *   get:
 *     summary: Get a rating by ID
 *     tags: [Ratings]
 *     parameters:
 *       - in: path
 *         name: id
 *         required: true
 *         schema:
 *           type: string
 *     responses:
 *       200:
 *         description: Rating found
 *       404:
 *         description: Rating not found
 *       500:
 *         description: Internal server error
 */
router.get('/ratings/:id', RatingController.getRating);

// Route to get all ratings by user ID
/**
 * @swagger
 * /api/ratings/user/{userId}:
 *   get:
 *     summary: Get all ratings for a user
 *     tags: [Ratings]
 *     parameters:
 *       - in: path
 *         name: userId
 *         required: true
 *         schema:
 *           type: string
 *     responses:
 *       200:
 *         description: Ratings for user found
 *       500:
 *         description: Internal server error
 */
router.get('/ratings/user/:userId', RatingController.getRatingsByUser);

// Route to get all ratings by resource ID
/**
 * @swagger
 * /api/ratings/resource/{resourceId}:
 *   get:
 *     summary: Get all ratings for a resource
 *     tags: [Ratings]
 *     parameters:
 *       - in: path
 *         name: resourceId
 *         required: true
 *         schema:
 *           type: string
 *     responses:
 *       200:
 *         description: Ratings for resource found
 *       500:
 *         description: Internal server error
 */
router.get('/ratings/resource/:resourceId', RatingController.getRatingsByResource);

// Route to update a rating by ID
/**
 * @swagger
 * /api/ratings/{id}:
 *   put:
 *     summary: Update a rating by ID
 *     tags: [Ratings]
 *     parameters:
 *       - in: path
 *         name: id
 *         required: true
 *         schema:
 *           type: string
 *     requestBody:
 *       required: true
 *       content:
 *         application/json:
 *           schema:
 *             type: object
 *             properties:
 *               rating:
 *                 type: number
 *                 minimum: 1
 *                 maximum: 5
 *     responses:
 *       200:
 *         description: Rating updated successfully
 *       404:
 *         description: Rating not found
 *       500:
 *         description: Internal server error
 */
router.put('/ratings/:id', RatingController.updateRating);

// Route to delete a rating by ID
/**
 * @swagger
 * /api/ratings/{id}:
 *   delete:
 *     summary: Delete a rating by ID
 *     tags: [Ratings]
 *     parameters:
 *       - in: path
 *         name: id
 *         required: true
 *         schema:
 *           type: string
 *     responses:
 *       200:
 *         description: Rating deleted successfully
 *       404:
 *         description: Rating not found
 *       500:
 *         description: Internal server error
 */
router.delete('/ratings/:id', RatingController.deleteRating);

module.exports = router;
