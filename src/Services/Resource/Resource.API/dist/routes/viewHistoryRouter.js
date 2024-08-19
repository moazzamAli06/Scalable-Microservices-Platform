"use strict";
var __importDefault = (this && this.__importDefault) || function (mod) {
    return (mod && mod.__esModule) ? mod : { "default": mod };
};
Object.defineProperty(exports, "__esModule", { value: true });
const express_1 = __importDefault(require("express"));
const viewHistoryController_1 = require("../controllers/viewHistoryController");
const router = express_1.default.Router();
const historyController = new viewHistoryController_1.HistoryController();
/**
 * @swagger
 * components:
 *   schemas:
 *     CreateHistoryDTO:
 *       type: object
 *       properties:
 *         userId:
 *           type: string
 *           description: The ID of the user associated with the history entry.
 *         resourceId:
 *           type: string
 *           description: The ID of the resource associated with the history entry.
 *         createdAt:
 *           type: string
 *           format: date-time
 *           description: The date and time when the history entry was created.
 *       required:
 *         - userId
 *         - resourceId
 */
/**
 * @swagger
 * /api/histories:
 *   post:
 *     summary: Create a new history entry
 *     tags: [History]
 *     requestBody:
 *       required: true
 *       content:
 *         application/json:
 *           schema:
 *             $ref: '#/components/schemas/CreateHistoryDTO'
 *     responses:
 *       201:
 *         description: The history entry was successfully created
 *       400:
 *         description: Bad request
 */
router.post('/', historyController.createHistory.bind(historyController));
/**
 * @swagger
 * /api/histories/{userId}/{resourceId}:
 *   get:
 *     summary: Get a history entry by user ID and resource ID
 *     tags: [History]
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
 *         description: The history entry description
 *       404:
 *         description: History entry not found
 */
router.get('/:userId/:resourceId', historyController.getHistoryByUserAndResource.bind(historyController));
/**
 * @swagger
 * /api/histories/{id}:
 *   delete:
 *     summary: Delete a history entry by ID
 *     tags: [History]
 *     parameters:
 *       - in: path
 *         name: id
 *         required: true
 *         schema:
 *           type: string
 *         description: The history entry ID
 *     responses:
 *       204:
 *         description: The history entry was successfully deleted
 *       404:
 *         description: History entry not found
 */
router.delete('/:id', historyController.deleteHistory.bind(historyController));
exports.default = router;
