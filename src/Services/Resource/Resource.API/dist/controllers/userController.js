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
exports.UserController = void 0;
const userService_1 = require("../services/userService");
class UserController {
    constructor() {
        this.userService = new userService_1.UserService();
    }
    createUser(req, res) {
        return __awaiter(this, void 0, void 0, function* () {
            const userDto = req.body;
            const user = yield this.userService.createUser(userDto);
            return res.status(201).json(user);
        });
    }
    getUserById(req, res) {
        return __awaiter(this, void 0, void 0, function* () {
            const { id } = req.params;
            const user = yield this.userService.getUserById(id);
            if (!user)
                return res.status(404).json({ message: 'User not found' });
            return res.status(200).json(user);
        });
    }
    updateUser(req, res) {
        return __awaiter(this, void 0, void 0, function* () {
            const { id } = req.params;
            const userDto = req.body;
            const user = yield this.userService.updateUser(id, userDto);
            if (!user)
                return res.status(404).json({ message: 'User not found' });
            return res.status(200).json(user);
        });
    }
    deleteUser(req, res) {
        return __awaiter(this, void 0, void 0, function* () {
            const { id } = req.params;
            const user = yield this.userService.deleteUser(id);
            if (!user)
                return res.status(404).json({ message: 'User not found' });
            return res.status(204).send();
        });
    }
    getAllUsers(req, res) {
        return __awaiter(this, void 0, void 0, function* () {
            console.log('getUsers');
            const users = yield this.userService.getAllUsers();
            return res.status(200).json(users);
        });
    }
}
exports.UserController = UserController;
