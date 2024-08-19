// src/dtos/downloadDTO.js

class DownloadHistoryDTO {
  constructor({ userId, resourceId, createdAt }) {
    this.userId = userId;
    this.resourceId = resourceId;
    this.createdAt = createdAt || new Date(); // Default to current date if not provided
  }
}

module.exports = DownloadHistoryDTO;
