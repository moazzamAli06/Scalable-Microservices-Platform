// src/controllers/downloadHistoryController.js

const DownloadService = require('../services/downloadService');

// Create a new download entry
exports.createDownload = async (req, res) => {
    try {
        const download = await DownloadService.createDownload(req.body);
        res.status(201).json(download);
    } catch (error) {
        res.status(500).json({ message: error.message });
    }
};

// Get downloads by user ID
exports.getDownloadsByUserId = async (req, res) => {
    try {
        const downloads = await DownloadService.getDownloadsByUserId(req.params.userId);
        res.json(downloads);
    } catch (error) {
        res.status(500).json({ message: error.message });
    }
};

// Get downloads by resource ID
exports.getDownloadsByResourceId = async (req, res) => {
    try {
        const downloads = await DownloadService.getDownloadsByResourceId(req.params.resourceId);
        res.json(downloads);
    } catch (error) {
        res.status(500).json({ message: error.message });
    }
};
