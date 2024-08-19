// src/services/interestService.js

const Interest = require('../models/interest');
const InterestDTO = require('../dtos/interestDTO');

exports.createInterest = async (interestDTO) => {
    try {
        const interest = new Interest(interestDTO);
        return await interest.save();
    } catch (error) {
        throw new Error('Error creating interest: ' + error.message);
    }
};

exports.getInterestById = async (id) => {
    try {
        return await Interest.findById(id);
    } catch (error) {
        throw new Error('Error fetching interest: ' + error.message);
    }
};

exports.updateInterest = async (id, interestDTO) => {
    try {
        return await Interest.findByIdAndUpdate(id, interestDTO, { new: true });
    } catch (error) {
        throw new Error('Error updating interest: ' + error.message);
    }
};

exports.getAllInterests = async () => {
    try {
        return await Interest.find();
    } catch (error) {
        throw new Error('Error fetching interests: ' + error.message);
    }
};
