import { Schema, model, Document, Types } from 'mongoose';

export interface IResourceTag extends Document {
    interestId: Types.ObjectId;
    resourceId: Types.ObjectId;
}

const resourceTagSchema = new Schema<IResourceTag>({
    interestId: { type: Schema.Types.ObjectId, ref: 'Interest', required: true },
    resourceId: { type: Schema.Types.ObjectId, ref: 'Resource', required: true },
});

export const ResourceTag = model<IResourceTag>('ResourceTag', resourceTagSchema);
