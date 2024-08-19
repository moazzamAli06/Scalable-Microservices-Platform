const express = require('express');
const router = express.Router();
const UserController = require('../controllers/userController');

/**
 * @swagger
 * components:
 *   schemas:
 *     User:
 *       type: object
 *       properties:
 *         id:
 *           type: string
 *           description: User ID
 *         email:
 *           type: string
 *           description: User email
 *         isActive:
 *           type: boolean
 *           description: Whether the user is active
 *         isDeleted:
 *           type: boolean
 *           description: Whether the user is deleted
 *         createdAt:
 *           type: string
 *           format: date-time
 *           description: User creation date
 *         modifiedAt:
 *           type: string
 *           format: date-time
 *           description: Last modification date
 *         modifiedBy:
 *           type: string
 *           description: ID of the user who last modified this user
 *   parameters:
 *     UserId:
 *       name: id
 *       in: path
 *       required: true
 *       description: User ID
 *       schema:
 *         type: string
 */

///**
// * @swagger
// * /api/users:
// *   post:
// *     summary: Create a new user
// *     requestBody:
// *       required: true
// *       content:
// *         application/json:
// *           schema:
// *             $ref: '#/components/schemas/User'
// *     responses:
// *       201:
// *         description: User created
// *         content:
// *           application/json:
// *             schema:
// *               $ref: '#/components/schemas/User'
// *       500:
// *         description: Server error
// */
//router.post('/', UserController.createUser);

/**
 * @swagger
 * /api/users/{id}:
 *   get:
 *     summary: Get a user by ID
 *       tags: [Users]
 *     parameters:
 *       - $ref: '#/components/parameters/UserId'
 *     responses:
 *       200:
 *         description: User found
 *         content:
 *           application/json:
 *             schema:
 *               $ref: '#/components/schemas/User'
 *       404:
 *         description: User not found
 *       500:
 *         description: Server error
 */
router.get('/:id', UserController.getUserById);

///**
// * @swagger
// * /api/users/{id}:
// *   put:
// *     summary: Update a user
// *     parameters:
// *       - $ref: '#/components/parameters/UserId'
// *     requestBody:
// *       required: true
// *       content:
// *         application/json:
// *           schema:
// *             $ref: '#/components/schemas/User'
// *     responses:
// *       200:
// *         description: User updated
// *         content:
// *           application/json:
// *             schema:
// *               $ref: '#/components/schemas/User'
// *       404:
// *         description: User not found
// *       500:
// *         description: Server error
// */
//router.put('/:id', UserController.updateUser);

///**
// * @swagger
// * /api/users/{id}:
// *   delete:
// *     summary: Soft delete a user
// *     parameters:
// *       - $ref: '#/components/parameters/UserId'
// *     responses:
// *       200:
// *         description: User soft deleted
// *         content:
// *           application/json:
// *             schema:
// *               $ref: '#/components/schemas/User'
// *       404:
// *         description: User not found
// *       500:
// *         description: Server error
// */
//router.delete('/:id', UserController.deleteUser);

/**
 * @swagger
 * /api/users:
 *   get:
 *     summary: Get all users
 *       tags: [Users]
 *     responses:
 *       200:
 *         description: List of users
 *         content:
 *           application/json:
 *             schema:
 *               type: array
 *               items:
 *                 $ref: '#/components/schemas/User'
 *       500:
 *         description: Server error
 */
router.get('/', UserController.getAllUsers);

module.exports = router;
