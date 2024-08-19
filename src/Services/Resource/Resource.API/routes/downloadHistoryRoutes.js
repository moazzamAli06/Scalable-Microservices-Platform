const express = require('express');
const router = express.Router();
const downloadHistoryController = require('../controllers/downloadHistoryController');

/**
 * @swagger
 * /:
 *   post:
 *     summary: Create a new download entry
 *     tags: [DownloadHistory]
 *     description: Creates a new entry in the download history.
 *     requestBody:
 *       required: true
 *       content:
 *         application/json:
 *           schema:
 *             type: object
 *             properties:
 *               userId:
 *                 type: string
 *                 example: "607c191e810c19729de860ea"
 *               resourceId:
 *                 type: string
 *                 example: "607c191e810c19729de860eb"
 *               createdAt:
 *                 type: string
 *                 format: date-time
 *                 example: "2024-08-18T15:00:00Z"
 *     responses:
 *       201:
 *         description: Successfully created
 *         content:
 *           application/json:
 *             schema:
 *               type: object
 *               properties:
 *                 userId:
 *                   type: string
 *                 resourceId:
 *                   type: string
 *                 createdAt:
 *                   type: string
 *                   format: date-time
 *       500:
 *         description: Internal server error
 */
router.post('/', downloadHistoryController.createDownload);

/**
 * @swagger
 * /user/{userId}:
 *   get:
 *     summary: Get downloads by user ID
 *     tags: [DownloadHistory]
 *     description: Retrieves all download entries associated with a user ID.
 *     parameters:
 *       - in: path
 *         name: userId
 *         required: true
 *         schema:
 *           type: string
 *     responses:
 *       200:
 *         description: Successfully retrieved
 *         content:
 *           application/json:
 *             schema:
 *               type: array
 *               items:
 *                 type: object
 *                 properties:
 *                   userId:
 *                     type: string
 *                   resourceId:
 *                     type: string
 *                   createdAt:
 *                     type: string
 *                     format: date-time
 *       500:
 *         description: Internal server error
 */
router.get('/user/:userId', downloadHistoryController.getDownloadsByUserId);

/**
 * @swagger
 * /resource/{resourceId}:
 *   get:
 *     summary: Get downloads by resource ID
 *     tags: [DownloadHistory]
 *     description: Retrieves all download entries associated with a resource ID.
 *     parameters:
 *       - in: path
 *         name: resourceId
 *         required: true
 *         schema:
 *           type: string
 *     responses:
 *       200:
 *         description: Successfully retrieved
 *         content:
 *           application/json:
 *             schema:
 *               type: array
 *               items:
 *                 type: object
 *                 properties:
 *                   userId:
 *                     type: string
 *                   resourceId:
 *                     type: string
 *                   createdAt:
 *                     type: string
 *                     format: date-time
 *       500:
 *         description: Internal server error
 */
router.get('/resource/:resourceId', downloadHistoryController.getDownloadsByResourceId);

module.exports = router;
