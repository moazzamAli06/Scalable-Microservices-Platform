const express = require('express');
const router = express.Router();
const PhaseController = require('../controllers/phaseController');

/**
 * @swagger
 * components:
 *   schemas:
 *     Phase:
 *       type: object
 *       properties:
 *         id:
 *           type: string
 *           description: Phase ID
 *         title:
 *           type: string
 *           description: Phase title
 *         isActive:
 *           type: boolean
 *           description: Whether the phase is active
 */

/**
 * @swagger
 * /api/phases:
 *   post:
 *     summary: Create a new phase
 *     tags: [Phase]
 *     requestBody:
 *       required: true
 *       content:
 *         application/json:
 *           schema:
 *             $ref: '#/components/schemas/Phase'
 *     responses:
 *       201:
 *         description: Phase created
 *         content:
 *           application/json:
 *             schema:
 *               $ref: '#/components/schemas/Phase'
 *       500:
 *         description: Server error
 */
router.post('/', PhaseController.createPhase);

/**
 * @swagger
 * /api/phases/{id}:
 *   get:
 *     summary: Get a phase by ID
 *     tags: [Phase]
 *     parameters:
 *       - name: id
 *         in: path
 *         required: true
 *         description: Phase ID
 *         schema:
 *           type: string
 *     responses:
 *       200:
 *         description: Phase found
 *         content:
 *           application/json:
 *             schema:
 *               $ref: '#/components/schemas/Phase'
 *       404:
 *         description: Phase not found
 *       500:
 *         description: Server error
 */
router.get('/:id', PhaseController.getPhaseById);

/**
 * @swagger
 * /api/phases/{id}:
 *   put:
 *     summary: Update a phase
 *     tags: [Phase]
 *     parameters:
 *       - name: id
 *         in: path
 *         required: true
 *         description: Phase ID
 *         schema:
 *           type: string
 *     requestBody:
 *       required: true
 *       content:
 *         application/json:
 *           schema:
 *             $ref: '#/components/schemas/Phase'
 *     responses:
 *       200:
 *         description: Phase updated
 *         content:
 *           application/json:
 *             schema:
 *               $ref: '#/components/schemas/Phase'
 *       404:
 *         description: Phase not found
 *       500:
 *         description: Server error
 */
router.put('/:id', PhaseController.updatePhase);

/**
 * @swagger
 * /api/phases:
 *   get:
 *     summary: Get all phases
 *     tags: [Phase]
 *     responses:
 *       200:
 *         description: List of phases
 *         content:
 *           application/json:
 *             schema:
 *               type: array
 *               items:
 *                 $ref: '#/components/schemas/Phase'
 *       500:
 *         description: Server error
 */
router.get('/', PhaseController.getAllPhases);

module.exports = router;
