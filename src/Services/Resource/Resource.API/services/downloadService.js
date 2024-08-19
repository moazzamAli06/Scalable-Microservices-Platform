const Download = require('../models/downloadHistory');
const DownloadHistoryDTO = require('../dtos/downloadHistoryDTO');

exports.createDownload = async (downloadDTO) => {
    try {
        const download = new Download(downloadDTO);
        return await download.save();
    } catch (error) {
        throw new Error(error.message);
    }
};

exports.getDownloadsByUserId = async (userId) => {
    try {
        return await Download.find({ userId });
    } catch (error) {
        throw new Error(error.message);
    }
};

exports.getDownloadsByResourceId = async (resourceId) => {
    try {
        return await Download.find({ resourceId });
    } catch (error) {
        throw new Error(error.message);
    }
};
