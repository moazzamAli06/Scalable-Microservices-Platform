// src/dtos/resourceDTO.js

class ResourceDTO {
  constructor(id, authorId, title, description, documentUrl, documentType, category, phase, visibilityLevel, isDeleted, createdAt, modifiedAt, modifiedBy) {
    this.id = id;
    this.authorId = authorId;
    this.title = title;
    this.description = description;
    this.documentUrl = documentUrl;
    this.documentType = documentType;
    this.category = category;
    this.phase = phase;
    this.visibilityLevel = visibilityLevel;
    this.isDeleted = isDeleted;
    this.createdAt = createdAt;
    this.modifiedAt = modifiedAt;
    this.modifiedBy = modifiedBy;
  }
}

module.exports = ResourceDTO;
