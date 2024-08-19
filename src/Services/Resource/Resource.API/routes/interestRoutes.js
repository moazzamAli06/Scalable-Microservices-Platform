const express = require('express');
const router = express.Router();
const InterestController = require('../controllers/interestController');

/**
 * @swagger
 * components:
 *   schemas:
 *     Interest:
 *       type: object
 *       properties:
 *         id:
 *           type: string
 *           description: Interest ID
 *         title:
 *           type: string
 *           description: Interest title
 *         isActive:
 *           type: boolean
 *           description: Whether the interest is active
 */

/**
 * @swagger
 * /api/interests:
 *   post:
 *     summary: Create a new interest
 *      tags: [Interest]
 *     requestBody:
 *       required: true
 *       content:
 *         application/json:
 *           schema:
 *             $ref: '#/components/schemas/Interest'
 *     responses:
 *       201:
 *         description: Interest created
 *         content:
 *           application/json:
 *             schema:
 *               $ref: '#/components/schemas/Interest'
 *       500:
 *         description: Server error
 */
router.post('/', InterestController.createInterest);

/**
 * @swagger
 * /api/interests/{id}:
 *   get:
 *     summary: Get an interest by ID
 *       tags: [Interest]
 *     parameters:
 *       - name: id
 *         in: path
 *         required: true
 *         description: Interest ID
 *         schema:
 *           type: string
 *     responses:
 *       200:
 *         description: Interest found
 *         content:
 *           application/json:
 *             schema:
 *               $ref: '#/components/schemas/Interest'
 *       404:
 *         description: Interest not found
 *       500:
 *         description: Server error
 */
router.get('/:id', InterestController.getInterestById);

/**
 * @swagger
 * /api/interests/{id}:
 *   put:
 *     summary: Update an interest
 *       tags: [Interest]
 *     parameters:
 *       - name: id
 *         in: path
 *         required: true
 *         description: Interest ID
 *         schema:
 *           type: string
 *     requestBody:
 *       required: true
 *       content:
 *         application/json:
 *           schema:
 *             $ref: '#/components/schemas/Interest'
 *     responses:
 *       200:
 *         description: Interest updated
 *         content:
 *           application/json:
 *             schema:
 *               $ref: '#/components/schemas/Interest'
 *       404:
 *         description: Interest not found
 *       500:
 *         description: Server error
 */
router.put('/:id', InterestController.updateInterest);

/**
 * @swagger
 * /api/interests:
 *   get:
 *     summary: Get all interests
 *       tags: [Interest]
 *     responses:
 *       200:
 *         description: List of interests
 *         content:
 *           application/json:
 *             schema:
 *               type: array
 *               items:
 *                 $ref: '#/components/schemas/Interest'
 *       500:
 *         description: Server error
 */
router.get('/', InterestController.getAllInterests);

module.exports = router;
