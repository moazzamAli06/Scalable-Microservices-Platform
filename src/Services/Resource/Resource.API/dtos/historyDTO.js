// src/dtos/historyDTO.js

class HistoryDTO {
  constructor(id, userId, resourceId, createdAt) {
    this.id = id;
    this.userId = userId;
    this.resourceId = resourceId;
    this.createdAt = createdAt;
  }
}

module.exports = HistoryDTO;
