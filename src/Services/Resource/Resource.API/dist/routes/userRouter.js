"use strict";
var __importDefault = (this && this.__importDefault) || function (mod) {
    return (mod && mod.__esModule) ? mod : { "default": mod };
};
Object.defineProperty(exports, "__esModule", { value: true });
const express_1 = __importDefault(require("express"));
const userController_1 = require("../controllers/userController");
const router = express_1.default.Router();
const userController = new userController_1.UserController();
/**
 * @swagger
 * tags:
 *   name: Users
 *   description: API for managing users
 */
/**
 * @swagger
 * components:
 *   schemas:
 *     CreateUserDTO:
 *       type: object
 *       properties:
 *         userId:
 *           type: string
 *           description: The unique identifier for the user.
 *         email:
 *           type: string
 *           description: The email address of the user.
 *         isActive:
 *           type: boolean
 *           description: Indicates whether the user is active.
 *         isDelete:
 *           type: boolean
 *           description: Indicates whether the user is deleted.
 *         createdAt:
 *           type: string
 *           format: date-time
 *           description: The date and time when the user was created.
 *         modifiedAt:
 *           type: string
 *           format: date-time
 *           description: The date and time when the user was last modified.
 *         modifiedBy:
 *           type: string
 *           description: The identifier of the user who last modified this user.
 *       required:
 *         - userId
 *         - email
 */
/**
 * @swagger
 * /api/users:
 *   get:
 *     summary: Get all users
 *     tags: [Users]
 *     responses:
 *       200:
 *         description: A list of users
 *         content:
 *           application/json:
 *             schema:
 *               type: array
 *               items:
 *                 $ref: '#/components/schemas/User'
 *       500:
 *         description: Internal server error
 */
router.get('/', userController.getAllUsers.bind(userController));
///**
// * @swagger
// * /api/users:
// *   post:
// *     summary: Create a new user
// *     tags: [Users]
// *     requestBody:
// *       required: true
// *       content:
// *         application/json:
// *           schema:
// *             $ref: '#/components/schemas/CreateUserDTO'
// *     responses:
// *       201:
// *         description: The user was successfully created
// *         content:
// *           application/json:
// *             schema:
// *               $ref: '#/components/schemas/User'
// *       400:
// *         description: Bad request
// *       500:
// *         description: Internal server error
// */
//router.post('/', userController.createUser.bind(userController));
/**
 * @swagger
 * /api/users/{id}:
 *   get:
 *     summary: Get a user by ID
 *     tags: [Users]
 *     parameters:
 *       - in: path
 *         name: id
 *         required: true
 *         schema:
 *           type: string
 *         description: The user ID
 *     responses:
 *       200:
 *         description: The user was successfully retrieved
 *         content:
 *           application/json:
 *             schema:
 *               $ref: '#/components/schemas/User'
 *       404:
 *         description: User not found
 *       500:
 *         description: Internal server error
 */
router.get('/:id', userController.getUserById.bind(userController));
///**
// * @swagger
// * /api/users/{id}:
// *   put:
// *     summary: Update a user by ID
// *     tags: [Users]
// *     parameters:
// *       - in: path
// *         name: id
// *         required: true
// *         schema:
// *           type: string
// *         description: The user ID
// *     requestBody:
// *       required: true
// *       content:
// *         application/json:
// *           schema:
// *             $ref: '#/components/schemas/UpdateUserDTO'
// *     responses:
// *       200:
// *         description: The user was successfully updated
// *         content:
// *           application/json:
// *             schema:
// *               $ref: '#/components/schemas/User'
// *       404:
// *         description: User not found
// *       500:
// *         description: Internal server error
// */
//router.put('/:id', userController.updateUser.bind(userController));
///**
// * @swagger
// * /api/users/{id}:
// *   delete:
// *     summary: Delete a user by ID
// *     tags: [Users]
// *     parameters:
// *       - in: path
// *         name: id
// *         required: true
// *         schema:
// *           type: string
// *         description: The user ID
// *     responses:
// *       204:
// *         description: The user was successfully deleted
// *       404:
// *         description: User not found
// *       500:
// *         description: Internal server error
// */
//router.delete('/:id', userController.deleteUser.bind(userController));
exports.default = router;
