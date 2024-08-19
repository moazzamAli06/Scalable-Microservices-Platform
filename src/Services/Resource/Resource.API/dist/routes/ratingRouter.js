"use strict";
var __importDefault = (this && this.__importDefault) || function (mod) {
    return (mod && mod.__esModule) ? mod : { "default": mod };
};
Object.defineProperty(exports, "__esModule", { value: true });
const express_1 = __importDefault(require("express"));
const ratingController_1 = require("../controllers/ratingController");
const router = express_1.default.Router();
const ratingController = new ratingController_1.RatingController();
/**
 * @swagger
 * tags:
 *   name: Ratings
 *   description: API for managing ratings
 */
/**
 * @swagger
 * components:
 *   schemas:
 *     CreateRatingDTO:
 *       type: object
 *       properties:
 *         userId:
 *           type: string
 *           description: The ID of the user who is giving the rating.
 *         resourceId:
 *           type: string
 *           description: The ID of the resource being rated.
 *       required:
 *         - userId
 *         - resourceId
 *     UpdateRatingDTO:
 *       type: object
 *       properties:
 *         userId:
 *           type: string
 *           description: The ID of the user who is updating the rating.
 *         resourceId:
 *           type: string
 *           description: The ID of the resource being updated.
 *       required:
 *         - userId
 *         - resourceId
 */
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
 *             $ref: '#/components/schemas/CreateRatingDTO'
 *     responses:
 *       201:
 *         description: The rating was successfully created
 *       400:
 *         description: Bad request
 *       500:
 *         description: Internal server error
 */
router.post('/', ratingController.createRating.bind(ratingController));
/**
 * @swagger
 * /api/ratings/{userId}/{resourceId}:
 *   get:
 *     summary: Get a rating by user ID and resource ID
 *     tags: [Ratings]
 *     parameters:
 *       - in: path
 *         name: userId
 *         required: true
 *         schema:
 *           type: string
 *         description: The user ID
 *       - in: path
 *         name: resourceId
 *         required: true
 *         schema:
 *           type: string
 *         description: The resource ID
 *     responses:
 *       200:
 *         description: The rating was successfully retrieved
 *         content:
 *           application/json:
 *             schema:
 *               $ref: '#/components/schemas/Rating'
 *       404:
 *         description: Rating not found
 *       500:
 *         description: Internal server error
 */
router.get('/:userId/:resourceId', ratingController.getRatingByUserAndResource.bind(ratingController));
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
 *         description: The rating ID
 *     responses:
 *       204:
 *         description: The rating was successfully deleted
 *       404:
 *         description: Rating not found
 *       500:
 *         description: Internal server error
 */
router.delete('/:id', ratingController.deleteRating.bind(ratingController));
exports.default = router;
