import { Schema, model, Document, Types } from 'mongoose';

export interface IHistory extends Document {
  userId: Types.ObjectId;
  resourceId: Types.ObjectId;
  createdAt: Date;
}

const historySchema = new Schema<IHistory>({
  userId: { type: Schema.Types.ObjectId, ref: 'User', required: true },
  resourceId: { type: Schema.Types.ObjectId, ref: 'Resource', required: true },
  createdAt: { type: Date, default: Date.now },
});

export const History = model<IHistory>('ViewHistory', historySchema);
