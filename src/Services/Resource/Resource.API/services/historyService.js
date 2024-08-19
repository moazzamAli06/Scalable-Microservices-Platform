// src/services/historyService.js

const History = require('../models/viewHistory');
const HistoryDTO = require('../dtos/historyDTO');

exports.createHistory = async (historyDTO) => {
    try {
        const history = new History(historyDTO);
        return await history.save();
    } catch (error) {
        throw new Error('Error creating history: ' + error.message);
    }
};

exports.getHistoriesByUserId = async (userId) => {
    try {
        return await History.find({ userId });
    } catch (error) {
        throw new Error('Error fetching histories: ' + error.message);
    }
};

exports.getHistoriesByResourceId = async (resourceId) => {
    try {
        return await History.find({ resourceId });
    } catch (error) {
        throw new Error('Error fetching histories: ' + error.message);
    }
};
