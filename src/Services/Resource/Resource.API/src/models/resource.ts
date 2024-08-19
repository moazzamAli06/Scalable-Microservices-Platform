import { Schema, model, Document, Types } from 'mongoose';

export interface IResource extends Document {
    authorId: Types.ObjectId;
    title: string;
    description: string;
    documentUrl: string;
    documentType: string;
    category: Types.ObjectId;
    phase: Types.ObjectId;
    visibilityLevel: string;
    isDeleted: boolean;
    createdAt: Date;
    modifiedAt?: Date;
    modifiedBy?: string;
}

const resourceSchema = new Schema<IResource>({
    authorId: { type: Schema.Types.ObjectId, ref: 'User', required: true },
    title: { type: String, required: true },
    description: { type: String, required: true },
    documentUrl: { type: String, required: true },
    documentType: { type: String, required: true },
    category: { type: Schema.Types.ObjectId, ref: 'Category', required: true },
    phase: { type: Schema.Types.ObjectId, ref: 'Phase', required: true },
    visibilityLevel: { type: String, required: true },
    isDeleted: { type: Boolean, default: false },
    createdAt: { type: Date, default: Date.now },
    modifiedAt: { type: Date },
    modifiedBy: { type: String },
});

export const Resource = model<IResource>('Resource', resourceSchema);
