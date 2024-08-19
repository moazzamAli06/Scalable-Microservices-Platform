import express from 'express';
import { DownloadController } from '../controllers/downloadHistoryController';

const router = express.Router();
const downloadController = new DownloadController();

/**
 * @swagger
 * /api/downloads:
 *   post:
 *     summary: Create a new download entry
 *     tags: [Download]
 *     requestBody:
 *       required: true
 *       content:
 *         application/json:
 *           schema:
 *             $ref: '#/components/schemas/CreateDownloadDTO'
 *     responses:
 *       201:
 *         description: The download entry was successfully created
 *       400:
 *         description: Bad request
 */
router.post('/', downloadController.createDownload.bind(downloadController));

/**
 * @swagger
 * /api/downloads/{userId}/{resourceId}:
 *   get:
 *     summary: Get a download entry by user ID and resource ID
 *     tags: [Download]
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
 *         description: The download entry description
 *       404:
 *         description: Download entry not found
 */
router.get('/:userId/:resourceId', downloadController.getDownloadByUserAndResource.bind(downloadController));

/**
 * @swagger
 * /api/downloads/{id}:
 *   delete:
 *     summary: Delete a download entry by ID
 *     tags: [Download]
 *     parameters:
 *       - in: path
 *         name: id
 *         required: true
 *         schema:
 *           type: string
 *         description: The download entry ID
 *     responses:
 *       204:
 *         description: The download entry was successfully deleted
 *       404:
 *         description: Download entry not found
 */
router.delete('/:id', downloadController.deleteDownload.bind(downloadController));

export default router;
