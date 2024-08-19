import { Schema, model, Document } from 'mongoose';

export interface IInterest extends Document {
    title: string;
    isActive: boolean;
}

const interestSchema = new Schema<IInterest>({
    title: { type: String, required: true },
    isActive: { type: Boolean, default: true },
});

export const Interest = model<IInterest>('Interest', interestSchema);
