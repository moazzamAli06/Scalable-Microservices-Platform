import mongoose from 'mongoose';

// Replace with your MongoDB connection string
const mongoUri: string = process.env.MONGODB_URL || 'mongodb://localhost:27017/Promentum-ResourceDb';

const connectDB = async (): Promise<void> => {
    try {
        await mongoose.connect(mongoUri);
        console.log('MongoDB connected');
    } catch (err) {
        console.error('MongoDB connection error:', err);
        process.exit(1); // Exit process with failure
    }
};

export default connectDB;
