// src/services/categoryService.js

const Category = require('../models/category');
const CategoryDTO = require('../dtos/categoryDTO');

exports.createCategory = async (categoryDTO) => {
    try {
        const category = new Category(categoryDTO);
        return await category.save();
    } catch (error) {
        throw new Error('Error creating category: ' + error.message);
    }
};

exports.getCategoryById = async (id) => {
    try {
        return await Category.findById(id);
    } catch (error) {
        throw new Error('Error fetching category: ' + error.message);
    }
};

exports.updateCategory = async (id, categoryDTO) => {
    try {
        return await Category.findByIdAndUpdate(id, categoryDTO, { new: true });
    } catch (error) {
        throw new Error('Error updating category: ' + error.message);
    }
};

exports.getAllCategories = async () => {
    try {
        return await Category.find();
    } catch (error) {
        throw new Error('Error fetching categories: ' + error.message);
    }
};
