import { Schema, model, Document, Types } from 'mongoose';

export interface IRating extends Document {
    userId: Types.ObjectId;
    resourceId: Types.ObjectId;
}

const ratingSchema = new Schema<IRating>({
    userId: { type: Schema.Types.ObjectId, ref: 'User', required: true },
    resourceId: { type: Schema.Types.ObjectId, ref: 'Resource', required: true },
});

export const Rating = model<IRating>('Rating', ratingSchema);
