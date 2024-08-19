const ResourceDTO = require('../dtos/resourceDTO');
const ResourceService = require('../services/resourceService');
exports.createResource = async (req, res) => {
    try {
        const { authorId, title, description, documentUrl, documentType, category, phase, visibilityLevel, isDeleted } = req.body;
        const resourceDTO = new ResourceDTO(null, authorId, title, description, documentUrl, documentType, category, phase, visibilityLevel, isDeleted, new Date(), new Date(), null);
        const newResource = await ResourceService.createResource(resourceDTO);
        res.status(201).json(newResource);
    } catch (error) {
        res.status(500).json({ message: error.message });
    }
};

exports.getResourceById = async (req, res) => {
    try {
        const resourceId = req.params.id;
        const resource = await ResourceService.getResourceById(resourceId);
        if (resource) {
            res.json(resource);
        } else {
            res.status(404).json({ message: 'Resource not found' });
        }
    } catch (error) {
        res.status(500).json({ message: error.message });
    }
};

exports.updateResource = async (req, res) => {
    try {
        const resourceId = req.params.id;
        const { authorId, title, description, documentUrl, documentType, category, phase, visibilityLevel, isDeleted } = req.body;
        const resourceDTO = new ResourceDTO(resourceId, authorId, title, description, documentUrl, documentType, category, phase, visibilityLevel, isDeleted, new Date(), new Date(), null);
        const updatedResource = await ResourceService.updateResource(resourceDTO);
        if (updatedResource) {
            res.json(updatedResource);
        } else {
            res.status(404).json({ message: 'Resource not found' });
        }
    } catch (error) {
        res.status(500).json({ message: error.message });
    }
};

exports.deleteResource = async (req, res) => {
    try {
        const resourceId = req.params.id;
        const result = await ResourceService.deleteResource(resourceId);
        if (result) {
            res.status(200).json({ message: 'Resource deleted' });
        } else {
            res.status(404).json({ message: 'Resource not found' });
        }
    } catch (error) {
        res.status(500).json({ message: error.message });
    }
};

exports.getAllResources = async (req, res) => {
    try {
        const resources = await ResourceService.getAllResources();
        res.json(resources);
    } catch (error) {
        res.status(500).json({ message: error.message });
    }
};
