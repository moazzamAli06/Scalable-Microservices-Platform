import { Request, Response } from 'express';
import { CategoryService } from '../services/categoryService';
import { CreateCategoryDTO, UpdateCategoryDTO } from '../dtos/categoryDto';

export class CategoryController {
    private categoryService: CategoryService = new CategoryService();

    async createCategory(req: Request, res: Response): Promise<Response> {
        const categoryDto: CreateCategoryDTO = req.body;
        const category = await this.categoryService.createCategory(categoryDto);
        return res.status(201).json(category);
    }

    async getCategoryById(req: Request, res: Response): Promise<Response> {
        const { id } = req.params;
        const category = await this.categoryService.getCategoryById(id);
        if (!category) return res.status(404).json({ message: 'Category not found' });
        return res.status(200).json(category);
    }

    async getCategories(req: Request, res: Response): Promise<Response> {
        const category = await this.categoryService.getCategories();
        if (!category) return res.status(404).json({ message: 'Category not found' });
        return res.status(200).json(category);
    }

    async updateCategory(req: Request, res: Response): Promise<Response> {
        const { id } = req.params;
        const categoryDto: UpdateCategoryDTO = req.body;
        const category = await this.categoryService.updateCategory(id, categoryDto);
        if (!category) return res.status(404).json({ message: 'Category not found' });
        return res.status(200).json(category);
    }

    async deleteCategory(req: Request, res: Response): Promise<Response> {
        const { id } = req.params;
        const category = await this.categoryService.deleteCategory(id);
        if (!category) return res.status(404).json({ message: 'Category not found' });
        return res.status(204).send();
    }
}
