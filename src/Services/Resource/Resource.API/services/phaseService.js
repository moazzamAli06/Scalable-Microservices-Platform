// src/services/phaseService.js

const Phase = require('../models/phase');
const PhaseDTO = require('../dtos/phaseDTO');

exports.createPhase = async (phaseDTO) => {
    try {
        const phase = new Phase(phaseDTO);
        return await phase.save();
    } catch (error) {
        throw new Error('Error creating phase: ' + error.message);
    }
};

exports.getPhaseById = async (id) => {
    try {
        return await Phase.findById(id);
    } catch (error) {
        throw new Error('Error fetching phase: ' + error.message);
    }
};

exports.updatePhase = async (id, phaseDTO) => {
    try {
        return await Phase.findByIdAndUpdate(id, phaseDTO, { new: true });
    } catch (error) {
        throw new Error('Error updating phase: ' + error.message);
    }
};

exports.getAllPhases = async () => {
    try {
        return await Phase.find();
    } catch (error) {
        throw new Error('Error fetching phases: ' + error.message);
    }
};
