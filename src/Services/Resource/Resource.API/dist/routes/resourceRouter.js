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
 * components:
 *   schemas:
 *     CreateResourceDTO:
 *       type: object
 *       properties:
 *         authorId:
 *           type: string
 *           description: The ID of the author of the resource.
 *         title:
 *           type: string
 *           description: The title of the resource.
 *         description:
 *           type: string
 *           description: The description of the resource.
 *         documentUrl:
 *           type: string
 *           description: The URL of the resource document.
 *         documentType:
 *           type: string
 *           description: The type of the document.
 *         category:
 *           type: string
 *           description: The category of the resource.
 *         phase:
 *           type: string
 *           description: The phase of the resource.
 *         visibilityLevel:
 *           type: string
 *           description: The visibility level of the resource.
 *         isDeleted:
 *           type: boolean
 *           description: Indicates whether the resource is deleted.
 *         createdAt:
 *           type: string
 *           format: date-time
 *           description: The date and time when the resource was created.
 *         modifiedAt:
 *           type: string
 *           format: date-time
 *           description: The date and time when the resource was last modified.
 *         modifiedBy:
 *           type: string
 *           description: The ID of the user who last modified the resource.
 *       required:
 *         - authorId
 *         - title
 *         - description
 *         - documentUrl
 *         - documentType
 *         - category
 *         - phase
 *         - visibilityLevel
 *     UpdateResourceDTO:
 *       type: object
 *       properties:
 *         title:
 *           type: string
 *           description: The title of the resource.
 *         description:
 *           type: string
 *           description: The description of the resource.
 *         documentUrl:
 *           type: string
 *           description: The URL of the resource document.
 *         documentType:
 *           type: string
 *           description: The type of the document.
 *         category:
 *           type: string
 *           description: The category of the resource.
 *         phase:
 *           type: string
 *           description: The phase of the resource.
 *         visibilityLevel:
 *           type: string
 *           description: The visibility level of the resource.
 *         isDeleted:
 *           type: boolean
 *           description: Indicates whether the resource is deleted.
 *         modifiedAt:
 *           type: string
 *           format: date-time
 *           description: The date and time when the resource was last modified.
 *         modifiedBy:
 *           type: string
 *           description: The ID of the user who last modified the resource.
 */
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
 * /api/resources/{userId}/{resourceId}:
 *   get:
 *     summary: Get a resource by ID
 *     tags: [Resource]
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
 *         description: The resource description by ID
 *       404:
 *         description: Resource not found
 */
router.get('/:userId/:resourceId', resourceController.getUserOwnedResourcesByResourceId.bind(resourceController));
/**
 * @swagger
 * /api/resources/{userId}:
 *   get:
 *     summary: Get a resource by ID
 *     tags: [Resource]
 *     parameters:
 *       - in: path
 *         name: userId
 *         required: true
 *         schema:
 *           type: string
 *         description: The user ID
 *     responses:
 *       200:
 *         description: The resource description by ID
 *       404:
 *         description: Resource not found
 */
router.get('/:userId', resourceController.getUserOwnedResources.bind(resourceController));
/**
 * @swagger
 * /api/resources/{userId}/{interestIds}:
 *   get:
 *     summary: Get resources for a user based on interest tags
 *     tags: [Resource]
 *     parameters:
 *       - in: query
 *         name: userId
 *         required: true
 *         schema:
 *           type: string
 *       - in: query
 *         name: interestIds
 *         required: true
 *         schema:
 *           type: array
 *           items:
 *             type: string
 *     responses:
 *       200:
 *         description: Resources fetched successfully
 *         content:
 *           application/json:
 *             schema:
 *               type: array
 *               items:
 *                 $ref: '#/components/schemas/Resource'
 *       400:
 *         description: Bad request
 */
router.get('/:userId/:interestIds', resourceController.getResourcesForUser.bind(resourceController));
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
