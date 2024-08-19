import { Schema, model, Document } from 'mongoose';

export interface IUser extends Document {
    _id: string;
    email: string;
    isActive: boolean;
    isDelete: boolean;
    createdAt: Date;
    modifiedAt?: Date;
    modifiedBy?: string;
}

const userSchema = new Schema<IUser>({
    _id: {
        type: String, // Use String for UUIDs
        required: true,
    },
    email: { type: String, required: true },
    isActive: { type: Boolean, default: true },
    isDelete: { type: Boolean, default: false },
    createdAt: { type: Date, default: Date.now },
    modifiedAt: { type: Date },
    modifiedBy: { type: String },
});

export const User = model<IUser>('User', userSchema);
