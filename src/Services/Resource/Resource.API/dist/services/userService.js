"use strict";
var __awaiter = (this && this.__awaiter) || function (thisArg, _arguments, P, generator) {
    function adopt(value) { return value instanceof P ? value : new P(function (resolve) { resolve(value); }); }
    return new (P || (P = Promise))(function (resolve, reject) {
        function fulfilled(value) { try { step(generator.next(value)); } catch (e) { reject(e); } }
        function rejected(value) { try { step(generator["throw"](value)); } catch (e) { reject(e); } }
        function step(result) { result.done ? resolve(result.value) : adopt(result.value).then(fulfilled, rejected); }
        step((generator = generator.apply(thisArg, _arguments || [])).next());
    });
};
Object.defineProperty(exports, "__esModule", { value: true });
exports.UserService = void 0;
const user_1 = require("../models/user");
class UserService {
    createUser(userDto) {
        return __awaiter(this, void 0, void 0, function* () {
            const newUser = new user_1.User({
                _id: userDto.userId,
                email: userDto.email,
                createdAt: userDto.createdAt,
                modifiedAt: userDto.modifiedAt,
                modifiedBy: userDto.modifiedBy,
                isActive: userDto.isActive,
                isDeleted: userDto.isDelete,
            });
            return newUser.save();
        });
    }
    getUserById(id) {
        return __awaiter(this, void 0, void 0, function* () {
            return user_1.User.findById(id).exec();
        });
    }
    updateUser(id, userDto) {
        return __awaiter(this, void 0, void 0, function* () {
            return user_1.User.findByIdAndUpdate(id, userDto, { new: true }).exec();
        });
    }
    deleteUser(id) {
        return __awaiter(this, void 0, void 0, function* () {
            return user_1.User.findByIdAndDelete(id).exec();
        });
    }
    getAllUsers() {
        return __awaiter(this, void 0, void 0, function* () {
            return user_1.User.find().exec();
        });
    }
}
exports.UserService = UserService;
