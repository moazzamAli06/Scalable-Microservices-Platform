import { Schema, model, Document } from 'mongoose';

export interface ICategory extends Document {
    title: string;
    isActive: boolean;
}

const categorySchema = new Schema<ICategory>({
    title: { type: String, required: true },
    isActive: { type: Boolean, default: true },
});

export const Category = model<ICategory>('Category', categorySchema);
