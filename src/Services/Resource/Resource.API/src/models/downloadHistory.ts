import { Schema, model, Document, Types } from 'mongoose';

export interface IDownload extends Document {
    userId: Types.ObjectId;
    resourceId: Types.ObjectId;
    createdAt: Date;
}

const downloadSchema = new Schema<IDownload>({
    userId: { type: Schema.Types.ObjectId, ref: 'User', required: true },
    resourceId: { type: Schema.Types.ObjectId, ref: 'Resource', required: true },
    createdAt: { type: Date, default: Date.now },
});

export const Download = model<IDownload>('DownloadHistory', downloadSchema);
