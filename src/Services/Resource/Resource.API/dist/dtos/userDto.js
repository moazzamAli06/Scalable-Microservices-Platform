"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
exports.UpdateUserDTO = exports.CreateUserDTO = void 0;
class CreateUserDTO {
    constructor(userId, email, isActive, isDelete, createdAt, modifiedAt, modifiedBy) {
        this.userId = userId;
        this.email = email;
        this.isActive = isActive;
        this.isDelete = isDelete;
        this.createdAt = createdAt;
        this.modifiedAt = modifiedAt;
        this.modifiedBy = modifiedBy;
    }
}
exports.CreateUserDTO = CreateUserDTO;
class UpdateUserDTO {
    constructor(userId, email, isActive, isDelete, modifiedAt, modifiedBy) {
        this.userId = userId;
        this.email = email;
        this.isActive = isActive;
        this.isDelete = isDelete;
        this.modifiedAt = modifiedAt;
        this.modifiedBy = modifiedBy;
    }
}
exports.UpdateUserDTO = UpdateUserDTO;
