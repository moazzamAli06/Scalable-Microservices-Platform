const express = require('express');
const router = express.Router();
const ResourceController = require('../controllers/resourceController');

/**
 * @swagger
 * components:
 *   schemas:
 *     Resource:
 *       type: object
 *       properties:
 *         id:
 *           type: string
 *           description: Resource ID
 *         authorId:
 *           type: string
 *           description: Author/User ID
 *         title:
 *           type: string
 *           description: Resource title
 *         description:
 *           type: string
 *           description: Resource description
 *         documentUrl:
 *           type: string
 *           description: URL to the document
 *         documentType:
 *           type: string
 *           description: Type of document
 *         category:
 *           type: string
 *           description: Category ID
 *         phase:
 *           type: string
 *           description: Phase ID
 *         visibilityLevel:
 *           type: string
 *           description: Visibility level of the resource
 *         isDeleted:
 *           type: boolean
 *           description: Whether the resource is deleted
 *         createdAt:
 *           type: string
 *           format: date-time
 *           description: Creation date
 *         modifiedAt:
 *           type: string
 *           format: date-time
 *           description: Last modification date
 *         modifiedBy:
 *           type: string
 *           description: User ID who last modified this resource
 */

/**
 * @swagger
 * /api/resources:
 *   post:
 *     summary: Create a new resource
 *      tags: [Resource]
 *     requestBody:
 *       required: true
 *       content:
 *         application/json:
 *           schema:
 *             $ref: '#/components/schemas/Resource'
 *     responses:
 *       201:
 *         description: Resource created
 *         content:
 *           application/json:
 *             schema:
 *               $ref: '#/components/schemas/Resource'
 *       500:
 *         description: Server error
 */
router.post('/', ResourceController.createResource);

/**
 * @swagger
 * /api/resources/{id}:
 *   get:
 *     summary: Get a resource by ID
 *     tags: [Resource]
 *     parameters:
 *       - name: id
 *         in: path
 *         required: true
 *         description: Resource ID
 *         schema:
 *           type: string
 *     responses:
 *       200:
 *         description: Resource found
 *         content:
 *           application/json:
 *             schema:
 *               $ref: '#/components/schemas/Resource'
 *       404:
 *         description: Resource not found
 *       500:
 *         description: Server error
 */
router.get('/:id', ResourceController.getResourceById);

/**
 * @swagger
 * /api/resources/{id}:
 *   put:
 *     summary: Update a resource
 *     tags: [Resource]
 *     parameters:
 *       - name: id
 *         in: path
 *         required: true
 *         description: Resource ID
 *         schema:
 *           type: string
 *     requestBody:
 *       required: true
 *       content:
 *         application/json:
 *           schema:
 *             $ref: '#/components/schemas/Resource'
 *     responses:
 *       200:
 *         description: Resource updated
 *         content:
 *           application/json:
 *             schema:
 *               $ref: '#/components/schemas/Resource'
 *       404:
 *         description: Resource not found
 *       500:
 *         description: Server error
 */
router.put('/:id', ResourceController.updateResource);

/**
 * @swagger
 * /api/resources/{id}:
 *   delete:
 *     summary: Soft delete a resource
 *      tags: [Resource]
 *     parameters:
 *       - name: id
 *         in: path
 *         required: true
 *         description: Resource ID
 *         schema:
 *           type: string
 *     responses:
 *       200:
 *         description: Resource soft deleted
 *         content:
 *           application/json:
 *             schema:
 *               $ref: '#/components/schemas/Resource'
 *       404:
 *         description: Resource not found
 *       500:
 *         description: Server error
 */
router.delete('/:id', ResourceController.deleteResource);

/**
 * @swagger
 * /api/resources:
 *   get:
 *     summary: Get all resources
 *      tags: [Resource]
 *     responses:
 *       200:
 *         description: List of resources
 *         content:
 *           application/json:
 *             schema:
 *               type: array
 *               items:
 *                 $ref: '#/components/schemas/Resource'
 *       500:
 *         description: Server error
 */
router.get('/', ResourceController.getAllResources);

module.exports = router;
