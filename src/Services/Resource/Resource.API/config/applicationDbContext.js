const mongoose = require('mongoose');

// Replace with your MongoDB connection string
const mongoUri = 'mongodb://localhost:27017/Promentum-ResourceDb';

const connectDB = async () => {
    try {
        await mongoose.connect(mongoUri, {
            useNewUrlParser: true,
            useUnifiedTopology: true
        });
        console.log('MongoDB connected');
    } catch (err) {
        console.error('MongoDB connection error:', err);
        process.exit(1); // Exit process with failure
    }
};

module.exports = connectDB;

