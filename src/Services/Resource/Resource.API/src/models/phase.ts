import { Schema, model, Document } from 'mongoose';

export interface IPhase extends Document {
    title: string;
    isActive: boolean;
}

const phaseSchema = new Schema<IPhase>({
    title: { type: String, required: true },
    isActive: { type: Boolean, default: true },
});

export const Phase = model<IPhase>('Phase', phaseSchema);
