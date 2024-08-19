"use strict";
var __importDefault = (this && this.__importDefault) || function (mod) {
    return (mod && mod.__esModule) ? mod : { "default": mod };
};
Object.defineProperty(exports, "__esModule", { value: true });
const express_1 = __importDefault(require("express"));
const phaseController_1 = require("../controllers/phaseController");
const router = express_1.default.Router();
const phaseController = new phaseController_1.PhaseController();
/**
 * @swagger
 * components:
 *   schemas:
 *     CreatePhaseDTO:
 *       type: object
 *       properties:
 *         title:
 *           type: string
 *           description: The title of the phase.
 *         isActive:
 *           type: boolean
 *           description: Indicates whether the phase is active.
 *       required:
 *         - title
 *     UpdatePhaseDTO:
 *       type: object
 *       properties:
 *         title:
 *           type: string
 *           description: The title of the phase.
 *         isActive:
 *           type: boolean
 *           description: Indicates whether the phase is active.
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
 *             $ref: '#/components/schemas/CreatePhaseDTO'
 *     responses:
 *       201:
 *         description: The phase was successfully created
 *       400:
 *         description: Bad request
 */
router.post('/', phaseController.createPhase.bind(phaseController));
/**
 * @swagger
 * /api/phases/{id}:
 *   get:
 *     summary: Get a phase by ID
 *     tags: [Phase]
 *     parameters:
 *       - in: path
 *         name: id
 *         required: true
 *         schema:
 *           type: string
 *         description: The phase ID
 *     responses:
 *       200:
 *         description: The phase description by ID
 *       404:
 *         description: Phase not found
 */
router.get('/:id', phaseController.getPhaseById.bind(phaseController));
/**
 * @swagger
 * /api/phases:
 *   get:
 *     summary: Get a phase by ID
 *     tags: [Phase]
 *     responses:
 *       200:
 *         description: The phase description by ID
 *       404:
 *         description: Phase not found
 */
router.get('/', phaseController.getPhases.bind(phaseController));
/**
 * @swagger
 * /api/phases/{id}:
 *   put:
 *     summary: Update a phase by ID
 *     tags: [Phase]
 *     parameters:
 *       - in: path
 *         name: id
 *         required: true
 *         schema:
 *           type: string
 *         description: The phase ID
 *     requestBody:
 *       required: true
 *       content:
 *         application/json:
 *           schema:
 *             $ref: '#/components/schemas/UpdatePhaseDTO'
 *     responses:
 *       200:
 *         description: The phase was successfully updated
 *       404:
 *         description: Phase not found
 */
router.put('/:id', phaseController.updatePhase.bind(phaseController));
/**
 * @swagger
 * /api/phases/{id}:
 *   delete:
 *     summary: Delete a phase by ID
 *     tags: [Phase]
 *     parameters:
 *       - in: path
 *         name: id
 *         required: true
 *         schema:
 *           type: string
 *         description: The phase ID
 *     responses:
 *       204:
 *         description: The phase was successfully deleted
 *       404:
 *         description: Phase not found
 */
router.delete('/:id', phaseController.deletePhase.bind(phaseController));
exports.default = router;
