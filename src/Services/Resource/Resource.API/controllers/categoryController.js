// src/controllers/categoryController.js

const categoryService = require('../services/categoryService');
const CategoryDTO = require('../dtos/categoryDTO');

class CategoryController {
    // Create a new category
    async createCategory(req, res) {
        try {
            const categoryDTO = new CategoryDTO(req.body);
            console.log(req.body);
            const createdCategory = await categoryService.createCategory(categoryDTO);
            res.status(201).json(createdCategory);
        } catch (error) {
            res.status(500).json({ message: error.message });
        }
    }

    // Get a category by ID
    async getCategoryById(req, res) {
        try {
            const id = req.params.id;
            const category = await categoryService.getCategoryById(id);
            if (!category) {
                return res.status(404).json({ message: 'Category not found' });
            }
            res.status(200).json(category);
        } catch (error) {
            res.status(500).json({ message: error.message });
        }
    }

    // Update a category
    async updateCategory(req, res) {
        try {
            const id = req.params.id;
            const categoryDTO = new CategoryDTO(req.body);
            const updatedCategory = await categoryService.updateCategory(id, categoryDTO);
            if (!updatedCategory) {
                return res.status(404).json({ message: 'Category not found' });
            }
            res.status(200).json(updatedCategory);
        } catch (error) {
            res.status(500).json({ message: error.message });
        }
    }

// Get all categories
    async getAllCategories(req, res) {
        try {
            const categories = await categoryService.getAllCategories();
            res.status(200).json(categories);
        } catch (error) {
            res.status(500).json({ message: error.message });
        }
    }
}


module.exports = new CategoryController();
