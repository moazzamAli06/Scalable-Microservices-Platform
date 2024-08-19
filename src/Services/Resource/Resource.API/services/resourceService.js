// src/services/resourceService.js

const Resource = require('../models/resource');
const ResourceDTO = require('../dtos/resourceDTO');

exports.createResource = async (resourceDTO) => {
    try {
        const resource = new Resource(resourceDTO);
        return await resource.save();
    } catch (error) {
        throw new Error('Error creating resource: ' + error.message);
    }
};

exports.getResourceById = async (id) => {
    try {
        return await Resource.findById(id);
    } catch (error) {
        throw new Error('Error fetching resource: ' + error.message);
    }
};

exports.updateResource = async (id, resourceDTO) => {
    try {
        return await Resource.findByIdAndUpdate(id, resourceDTO, { new: true });
    } catch (error) {
        throw new Error('Error updating resource: ' + error.message);
    }
};

exports.deleteResource = async (id) => {
    try {
        return await Resource.findByIdAndDelete(id);
    } catch (error) {
        throw new Error('Error deleting resource: ' + error.message);
    }
};

exports.getAllResources = async () => {
    try {
        return await Resource.find();
    } catch (error) {
        throw new Error('Error fetching resources: ' + error.message);
    }
};
