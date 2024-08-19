const express = require('express');
const router = express.Router();
const HistoryController = require('../controllers/viewHistoryController');

/**
 * @swagger
 * components:
 *   schemas:
 *     History:
 *       type: object
 *       properties:
 *         id:
 *           type: string
 *           description: History ID
 *         userId:
 *           type: string
 *           description: User ID
 *         resourceId:
 *           type: string
 *           description: Resource ID
 *         createdAt:
 *           type: string
 *           format: date-time
 *           description: Creation date
 */

/**
 * @swagger
 * /api/histories:
 *   post:
 *     summary: Create a new history entry
 *      tags: [ViewHistory]
 *     requestBody:
 *       required: true
 *       content:
 *         application/json:
 *           schema:
 *             $ref: '#/components/schemas/History'
 *     responses:
 *       201:
 *         description: History entry created
 *         content:
 *           application/json:
 *             schema:
 *               $ref: '#/components/schemas/History'
 *       500:
 *         description: Server error
 */
router.post('/', HistoryController.createHistory);

/**
 * @swagger
 * /api/histories/user/{userId}:
 *   get:
 *     summary: Get histories by user ID
 *      tags: [ViewHistory]
 *     parameters:
 *       - name: userId
 *         in: path
 *         required: true
 *         description: User ID
 *         schema:
 *           type: string
 *     responses:
 *       200:
 *         description: List of histories for the user
 *         content:
 *           application/json:
 *             schema:
 *               type: array
 *               items:
 *                 $ref: '#/components/schemas/History'
 *       500:
 *         description: Server error
 */
router.get('/user/:userId', HistoryController.getHistoriesByUserId);

/**
 * @swagger
 * /api/histories/resource/{resourceId}:
 *   get:
 *     summary: Get histories by resource ID
 *      tags: [ViewHistory]
 *     parameters:
 *       - name: resourceId
 *         in: path
 *         required: true
 *         description: Resource ID
 *         schema:
 *           type: string
 *     responses:
 *       200:
 *         description: List of histories for the resource
 *         content:
 *           application/json:
 *             schema:
 *               type: array
 *               items:
 *                 $ref: '#/components/schemas/History'
 *       500:
 *         description: Server error
 */
router.get('/resource/:resourceId', HistoryController.getHistoriesByResourceId);

module.exports = router;
