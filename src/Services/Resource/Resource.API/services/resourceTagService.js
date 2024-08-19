const ResourceTag = require('../models/ResourceTag');
const ResourceTagDTO = require('../dtos/resourceTagDTO');

exports.createResourceTag = async (resourceTagDTO) => {
    try {
        const resourceTag = new ResourceTag(resourceTagDTO);
        return await resourceTag.save();
    } catch (error) {
        throw new Error(error.message);
    }
};

exports.getTagsByResourceId = async (resourceId) => {
    try {
        return await ResourceTag.find({ resourceId });
    } catch (error) {
        throw new Error(error.message);
    }
};

exports.getTagsByInterestId = async (interestId) => {
    try {
        return await ResourceTag.find({ interestId });
    } catch (error) {
        throw new Error(error.message);
    }
};
