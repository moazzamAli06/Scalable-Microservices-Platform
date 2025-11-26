import mongoose from 'mongoose';
import config from './config';

// Replace with your MongoDB connection string
const mongoUri: string = config.MONGODB_URL;
console.log(mongoUri);
const connectDB = async (): Promise<void> => {
    try {
        await mongoose.connect(mongoUri);
        //console.log('MongoDB connected');
    } catch (err) {
        //console.error('MongoDB connection error:', err);
        process.exit(1); // Exit process with failure
    }
};

export default connectDB;
