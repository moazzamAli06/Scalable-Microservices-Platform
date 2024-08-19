// src/dtos/userDTO.js

class UserDTO {
    constructor(userId, email, createdAt, modifiedAt, isActive, isDeleted, modifiedBy) {
        this.userId = userId
        this.email = email;
        this.createdAt = createdAt;
        this.modifiedAt = modifiedAt;
        this.isActive = isActive;
        this.isDeleted = isDeleted;
        this.modifiedBy = modifiedBy;
    }
}

module.exports = UserDTO;
