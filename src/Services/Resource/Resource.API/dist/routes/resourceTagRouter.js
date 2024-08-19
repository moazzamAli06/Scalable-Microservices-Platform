"use strict";
var __importDefault = (this && this.__importDefault) || function (mod) {
    return (mod && mod.__esModule) ? mod : { "default": mod };
};
Object.defineProperty(exports, "__esModule", { value: true });
const express_1 = __importDefault(require("express"));
const resourceTagController_1 = require("../controllers/resourceTagController");
const router = express_1.default.Router();
const resourceTagController = new resourceTagController_1.ResourceTagController();
/**
 * @swagger
 * components:
 *   schemas:
 *     CreateResourceTagDTO:
 *       type: object
 *       properties:
 *         interestId:
 *           type: string
 *           description: The ID of the interest associated with the resource.
 *         resourceId:
 *           type: string
 *           description: The ID of the resource being tagged.
 *       required:
 *         - interestId
 *         - resourceId
 */
/**
 * @swagger
 * /api/resourceTags:
 *   post:
 *     summary: Create a new resource tag
 *     tags: [ResourceTag]
 *     requestBody:
 *       required: true
 *       content:
 *         application/json:
 *           schema:
 *             $ref: '#/components/schemas/CreateResourceTagDTO'
 *     responses:
 *       201:
 *         description: The resource tag was successfully created
 *       400:
 *         description: Bad request
 */
router.post('/', resourceTagController.createResourceTag.bind(resourceTagController));
/**
 * @swagger
 * /api/resourceTags/{id}:
 *   get:
 *     summary: Get a resource tag by ID
 *     tags: [ResourceTag]
 *     parameters:
 *       - in: path
 *         name: id
 *         required: true
 *         schema:
 *           type: string
 *         description: The resource tag ID
 *     responses:
 *       200:
 *         description: The resource tag description by ID
 *       404:
 *         description: ResourceTag not found
 */
router.get('/:id', resourceTagController.getResourceTagById.bind(resourceTagController));
/**
 * @swagger
 * /api/resourceTags/{id}:
 *   delete:
 *     summary: Delete a resource tag by ID
 *     tags: [ResourceTag]
 *     parameters:
 *       - in: path
 *         name: id
 *         required: true
 *         schema:
 *           type: string
 *         description: The resource tag ID
 *     responses:
 *       204:
 *         description: The resource tag was successfully deleted
 *       404:
 *         description: ResourceTag not found
 */
router.delete('/:id', resourceTagController.deleteResourceTag.bind(resourceTagController));
exports.default = router;
