const express = require('express');
const router = express.Router();
const ResourceTagController = require('../controllers/resourceTagController');

/**
 * @swagger
 * components:
 *   schemas:
 *     ResourceTag:
 *       type: object
 *       properties:
 *         interestId:
 *           type: string
 *           description: Interest ID
 *         resourceId:
 *           type: string
 *           description: Resource ID
 */

/**
 * @swagger
 * /api/resource-tags:
 *   post:
 *     summary: Create a new resource tag
 *      tags: [ResourceTag]
 *     requestBody:
 *       required: true
 *       content:
 *         application/json:
 *           schema:
 *             $ref: '#/components/schemas/ResourceTag'
 *     responses:
 *       201:
 *         description: Resource tag created
 *         content:
 *           application/json:
 *             schema:
 *               $ref: '#/components/schemas/ResourceTag'
 *       500:
 *         description: Server error
 */
router.post('/', ResourceTagController.createResourceTag);

/**
 * @swagger
 * /api/resource-tags/resource/{resourceId}:
 *   get:
 *     summary: Get tags by resource ID
 *       tags: [ResourceTag]
 *     parameters:
 *       - name: resourceId
 *         in: path
 *         required: true
 *         description: Resource ID
 *         schema:
 *           type: string
 *     responses:
 *       200:
 *         description: List of tags for the resource
 *         content:
 *           application/json:
 *             schema:
 *               type: array
 *               items:
 *                 $ref: '#/components/schemas/ResourceTag'
 *       500:
 *         description: Server error
 */
router.get('/resource/:resourceId', ResourceTagController.getTagsByResourceId);

/**
 * @swagger
 * /api/resource-tags/interest/{interestId}:
 *   get:
 *     summary: Get tags by interest ID
 *       tags: [ResourceTag]
 *     parameters:
 *       - name: interestId
 *         in: path
 *         required: true
 *         description: Interest ID
 *         schema:
 *           type: string
 *     responses:
 *       200:
 *         description: List of tags for the interest
 *         content:
 *           application/json:
 *             schema:
 *               type: array
 *               items:
 *                 $ref: '#/components/schemas/ResourceTag'
 *       500:
 *         description: Server error
 */
router.get('/interest/:interestId', ResourceTagController.getTagsByInterestId);

module.exports = router;
