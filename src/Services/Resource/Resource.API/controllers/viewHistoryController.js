const HistoryDTO = require('../dtos/historyDTO');
const HistoryService = require('../services/historyService');

exports.createHistory = async (req, res) => {
    try {
        const { userId, resourceId } = req.body;
        const historyDTO = new HistoryDTO(null, userId, resourceId, new Date());
        const newHistory = await HistoryService.createHistory(historyDTO);
        res.status(201).json(newHistory);
    } catch (error) {
        res.status(500).json({ message: error.message });
    }
};

exports.getHistoriesByUserId = async (req, res) => {
    try {
        const userId = req.params.userId;
        const histories = await HistoryService.getHistoriesByUserId(userId);
        res.json(histories);
    } catch (error) {
        res.status(500).json({ message: error.message });
    }
};

exports.getHistoriesByResourceId = async (req, res) => {
    try {
        const resourceId = req.params.resourceId;
        const histories = await HistoryService.getHistoriesByResourceId(resourceId);
        res.json(histories);
    } catch (error) {
        res.status(500).json({ message: error.message });
    }
};
