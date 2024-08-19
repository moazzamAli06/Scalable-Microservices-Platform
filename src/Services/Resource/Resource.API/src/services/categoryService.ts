import { Category, ICategory } from '../models/category';
import { CreateCategoryDTO, UpdateCategoryDTO } from '../dtos/categoryDto';

export class CategoryService {
    async createCategory(categoryDto: CreateCategoryDTO): Promise<ICategory> {
        const category = new Category(categoryDto);
        return category.save();
    }

    async getCategoryById(id: string): Promise<ICategory | null> {
        return Category.findById(id).exec();
    }
    async getCategories(): Promise<ICategory[] | null> {
        return Category.find().exec();
    }

    async updateCategory(id: string, categoryDto: UpdateCategoryDTO): Promise<ICategory | null> {
        return Category.findByIdAndUpdate(id, categoryDto, { new: true }).exec();
    }

    async deleteCategory(id: string): Promise<ICategory | null> {
        return Category.findByIdAndDelete(id).exec();
    }
}
