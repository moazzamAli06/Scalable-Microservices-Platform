"use strict";
var __importDefault = (this && this.__importDefault) || function (mod) {
    return (mod && mod.__esModule) ? mod : { "default": mod };
};
Object.defineProperty(exports, "__esModule", { value: true });
const express_1 = __importDefault(require("express"));
const resourceController_1 = require("../controllers/resourceController");
/*import { authMiddleware, authorize } from '../middleware/authMiddleware';*/
const router = express_1.default.Router();
const resourceController = new resourceController_1.ResourceController();
/**
 * @swagger
 * /api/resources:
 *   post:
 *     summary: Create a new resource
 *     tags: [Resource]
 *     requestBody:
 *       required: true
 *       content:
 *         application/json:
 *           schema:
 *             $ref: '#/components/schemas/CreateResourceDTO'
 *     responses:
 *       201:
 *         description: The resource was successfully created
 *       400:
 *         description: Bad request
 *       401:
 *         description: Unauthorized
 *       403:
 *         description: Forbidden
 */
router.post('/', resourceController.createResource.bind(resourceController));
/*router.get('/', authMiddleware, authorize(['admin', 'user']), someController.someMethod.bind(someController));*/
/**
 * @swagger
 * /api/resources/{id}:
 *   get:
 *     summary: Get a resource by ID
 *     tags: [Resource]
 *     parameters:
 *       - in: path
 *         name: id
 *         required: true
 *         schema:
 *           type: string
 *         description: The resource ID
 *     responses:
 *       200:
 *         description: The resource description by ID
 *       404:
 *         description: Resource not found
 */
router.get('/:id', resourceController.getResourceById.bind(resourceController));
/**
 * @swagger
 * /api/resources/{id}:
 *   put:
 *     summary: Update a resource by ID
 *     tags: [Resource]
 *     parameters:
 *       - in: path
 *         name: id
 *         required: true
 *         schema:
 *           type: string
 *         description: The resource ID
 *     requestBody:
 *       required: true
 *       content:
 *         application/json:
 *           schema:
 *             $ref: '#/components/schemas/UpdateResourceDTO'
 *     responses:
 *       200:
 *         description: The resource was successfully updated
 *       404:
 *         description: Resource not found
 */
router.put('/:id', resourceController.updateResource.bind(resourceController));
/**
 * @swagger
 * /api/resources/{id}:
 *   delete:
 *     summary: Delete a resource by ID
 *     tags: [Resource]
 *     parameters:
 *       - in: path
 *         name: id
 *         required: true
 *         schema:
 *           type: string
 *         description: The resource ID
 *     responses:
 *       204:
 *         description: The resource was successfully deleted
 *       404:
 *         description: Resource not found
 */
router.delete('/:id', resourceController.deleteResource.bind(resourceController));
exports.default = router;
