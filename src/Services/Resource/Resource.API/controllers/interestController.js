// src/controllers/interestController.js

const InterestService = require('../services/interestService');

// Create a new interest
exports.createInterest = async (req, res) => {
    try {
        const interest = await InterestService.createInterest(req.body);
        res.status(201).json(interest);
    } catch (error) {
        res.status(500).json({ message: error.message });
    }
};

// Get an interest by ID
exports.getInterestById = async (req, res) => {
    try {
        const interest = await InterestService.getInterestById(req.params.id);
        if (!interest) return res.status(404).json({ message: 'Interest not found' });
        res.json(interest);
    } catch (error) {
        res.status(500).json({ message: error.message });
    }
};

// Update an interest
exports.updateInterest = async (req, res) => {
    try {
        const interest = await InterestService.updateInterest(req.params.id, req.body);
        if (!interest) return res.status(404).json({ message: 'Interest not found' });
        res.json(interest);
    } catch (error) {
        res.status(500).json({ message: error.message });
    }
};

// Get all interests
exports.getAllInterests = async (req, res) => {
    try {
        const interests = await InterestService.getAllInterests();
        res.json(interests);
    } catch (error) {
        res.status(500).json({ message: error.message });
    }
};
