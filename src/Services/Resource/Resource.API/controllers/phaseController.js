// src/controllers/phaseController.js

const PhaseService = require('../services/phaseService');
const PhaseDTO = require('../dtos/phaseDTO');

class PhaseController {
    // Create a new phase
    async createPhase(req, res) {
        try {
            const { title, isActive } = req.body;
            const phase = await PhaseService.createPhase({ title, isActive });
            const phaseDTO = new PhaseDTO(phase._id, phase.title, phase.isActive);
            res.status(201).json(phaseDTO);
        } catch (error) {
            res.status(500).json({ message: error.message });
        }
    }

    // Get a phase by ID
    async getPhaseById(req, res) {
        try {
            const phase = await PhaseService.getPhaseById(req.params.id);
            if (!phase) return res.status(404).json({ message: 'Phase not found' });
            const phaseDTO = new PhaseDTO(phase._id, phase.title, phase.isActive);
            res.json(phaseDTO);
        } catch (error) {
            res.status(500).json({ message: error.message });
        }
    }

    // Update a phase
    async updatePhase(req, res) {
        try {
            const { title, isActive } = req.body;
            const phase = await PhaseService.updatePhase(req.params.id, { title, isActive });
            if (!phase) return res.status(404).json({ message: 'Phase not found' });
            const phaseDTO = new PhaseDTO(phase._id, phase.title, phase.isActive);
            res.json(phaseDTO);
        } catch (error) {
            res.status(500).json({ message: error.message });
        }
    }

    // Get all phases
    async getAllPhases(req, res) {
        try {
            const phases = await PhaseService.getAllPhases();
            const phaseDTOs = phases.map(phase => new PhaseDTO(phase._id, phase.title, phase.isActive));
            res.json(phaseDTOs);
        } catch (error) {
            res.status(500).json({ message: error.message });
        }
    }
}

module.exports = new PhaseController();
