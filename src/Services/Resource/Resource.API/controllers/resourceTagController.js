// src/controllers/resourceTagController.js

const ResourceTagService = require('../services/resourceTagService');

// Create a new resource tag
exports.createResourceTag = async (req, res) => {
    try {
        const resourceTag = await ResourceTagService.createResourceTag(req.body);
        res.status(201).json(resourceTag);
    } catch (error) {
        res.status(500).json({ message: error.message });
    }
};

// Get tags by resource ID
exports.getTagsByResourceId = async (req, res) => {
    try {
        const tags = await ResourceTagService.getTagsByResourceId(req.params.resourceId);
        res.json(tags);
    } catch (error) {
        res.status(500).json({ message: error.message });
    }
};

// Get tags by interest ID
exports.getTagsByInterestId = async (req, res) => {
    try {
        const tags = await ResourceTagService.getTagsByInterestId(req.params.interestId);
        res.json(tags);
    } catch (error) {
        res.status(500).json({ message: error.message });
    }
};
