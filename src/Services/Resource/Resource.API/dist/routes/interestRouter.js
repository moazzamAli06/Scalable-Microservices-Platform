"use strict";
var __importDefault = (this && this.__importDefault) || function (mod) {
    return (mod && mod.__esModule) ? mod : { "default": mod };
};
Object.defineProperty(exports, "__esModule", { value: true });
const express_1 = __importDefault(require("express"));
const interestController_1 = require("../controllers/interestController");
const router = express_1.default.Router();
const interestController = new interestController_1.InterestController();
/**
 * @swagger
 * components:
 *   schemas:
 *     CreateInterestDTO:
 *       type: object
 *       properties:
 *         title:
 *           type: string
 *           description: The title of the interest.
 *         isActive:
 *           type: boolean
 *           description: Indicates whether the interest is active.
 *       required:
 *         - title
 *     UpdateInterestDTO:
 *       type: object
 *       properties:
 *         title:
 *           type: string
 *           description: The title of the interest.
 *         isActive:
 *           type: boolean
 *           description: Indicates whether the interest is active.
 */
/**
 * @swagger
 * /api/interests:
 *   post:
 *     summary: Create a new interest
 *     tags: [Interest]
 *     requestBody:
 *       required: true
 *       content:
 *         application/json:
 *           schema:
 *             $ref: '#/components/schemas/CreateInterestDTO'
 *     responses:
 *       201:
 *         description: The interest was successfully created
 *       400:
 *         description: Bad request
 */
router.post('/', interestController.createInterest.bind(interestController));
/**
 * @swagger
 * /api/interests/{id}:
 *   get:
 *     summary: Get an interest by ID
 *     tags: [Interest]
 *     parameters:
 *       - in: path
 *         name: id
 *         required: true
 *         schema:
 *           type: string
 *         description: The interest ID
 *     responses:
 *       200:
 *         description: The interest description by ID
 *       404:
 *         description: Interest not found
 */
router.get('/:id', interestController.getInterestById.bind(interestController));
/**
 * @swagger
 * /api/interests:
 *   get:
 *     summary: Get an interest by ID
 *     tags: [Interest]
 *     responses:
 *       200:
 *         description: The interest description by ID
 *       404:
 *         description: Interest not found
 */
router.get('/', interestController.getInterests.bind(interestController));
/**
 * @swagger
 * /api/interests/{id}:
 *   put:
 *     summary: Update an interest by ID
 *     tags: [Interest]
 *     parameters:
 *       - in: path
 *         name: id
 *         required: true
 *         schema:
 *           type: string
 *         description: The interest ID
 *     requestBody:
 *       required: true
 *       content:
 *         application/json:
 *           schema:
 *             $ref: '#/components/schemas/UpdateInterestDTO'
 *     responses:
 *       200:
 *         description: The interest was successfully updated
 *       404:
 *         description: Interest not found
 */
router.put('/:id', interestController.updateInterest.bind(interestController));
/**
 * @swagger
 * /api/interests/{id}:
 *   delete:
 *     summary: Delete an interest by ID
 *     tags: [Interest]
 *     parameters:
 *       - in: path
 *         name: id
 *         required: true
 *         schema:
 *           type: string
 *         description: The interest ID
 *     responses:
 *       204:
 *         description: The interest was successfully deleted
 *       404:
 *         description: Interest not found
 */
router.delete('/:id', interestController.deleteInterest.bind(interestController));
exports.default = router;
