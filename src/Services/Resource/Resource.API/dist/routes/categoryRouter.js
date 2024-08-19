"use strict";
var __importDefault = (this && this.__importDefault) || function (mod) {
    return (mod && mod.__esModule) ? mod : { "default": mod };
};
Object.defineProperty(exports, "__esModule", { value: true });
const express_1 = __importDefault(require("express"));
const categoryController_1 = require("../controllers/categoryController");
const router = express_1.default.Router();
const categoryController = new categoryController_1.CategoryController();
/**
 * @swagger
 * components:
 *   schemas:
 *     CreateCategoryDTO:
 *       type: object
 *       properties:
 *         title:
 *           type: string
 *           description: The title of the category.
 *         isActive:
 *           type: boolean
 *           description: Indicates whether the category is active.
 *       required:
 *         - title
 *     UpdateCategoryDTO:
 *       type: object
 *       properties:
 *         title:
 *           type: string
 *           description: The title of the category.
 *         isActive:
 *           type: boolean
 *           description: Indicates whether the category is active.
 */
/**
 * @swagger
 * /api/categories:
 *   post:
 *     summary: Create a new category
 *     tags: [Category]
 *     requestBody:
 *       required: true
 *       content:
 *         application/json:
 *           schema:
 *             $ref: '#/components/schemas/CreateCategoryDTO'
 *     responses:
 *       201:
 *         description: The category was successfully created
 *       400:
 *         description: Bad request
 */
router.post('/', categoryController.createCategory.bind(categoryController));
/**
 * @swagger
 * /api/categories/{id}:
 *   get:
 *     summary: Get a category by ID
 *     tags: [Category]
 *     parameters:
 *       - in: path
 *         name: id
 *         required: true
 *         schema:
 *           type: string
 *         description: The category ID
 *     responses:
 *       200:
 *         description: The category details
 *         content:
 *           application/json:
 *             schema:
 *               $ref: '#/components/schemas/Category'
 *       404:
 *         description: Category not found
 */
router.get('/:id', categoryController.getCategoryById.bind(categoryController));
/**
 * @swagger
 * /api/categories:
 *   get:
 *     summary: Get a category by ID
 *     tags: [Category]
 *     responses:
 *       200:
 *         description: The category details
 *         content:
 *           application/json:
 *             schema:
 *               $ref: '#/components/schemas/Category'
 *       404:
 *         description: Category not found
 */
router.get('/', categoryController.getCategories.bind(categoryController));
/**
 * @swagger
 * /api/categories/{id}:
 *   put:
 *     summary: Update a category by ID
 *     tags: [Category]
 *     parameters:
 *       - in: path
 *         name: id
 *         required: true
 *         schema:
 *           type: string
 *         description: The category ID
 *     requestBody:
 *       required: true
 *       content:
 *         application/json:
 *           schema:
 *             $ref: '#/components/schemas/UpdateCategoryDTO'
 *     responses:
 *       200:
 *         description: The category was successfully updated
 *         content:
 *           application/json:
 *             schema:
 *               $ref: '#/components/schemas/Category'
 *       404:
 *         description: Category not found
 */
router.put('/:id', categoryController.updateCategory.bind(categoryController));
/**
 * @swagger
 * /api/categories/{id}:
 *   delete:
 *     summary: Delete a category by ID
 *     tags: [Category]
 *     parameters:
 *       - in: path
 *         name: id
 *         required: true
 *         schema:
 *           type: string
 *         description: The category ID
 *     responses:
 *       204:
 *         description: The category was successfully deleted
 *       404:
 *         description: Category not found
 */
router.delete('/:id', categoryController.deleteCategory.bind(categoryController));
exports.default = router;
