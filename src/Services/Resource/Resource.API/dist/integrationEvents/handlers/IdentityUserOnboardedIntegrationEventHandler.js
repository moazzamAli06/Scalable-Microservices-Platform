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
const userService_1 = require("../../services/userService"); // Ensure this is the correct import path
const userDto_1 = require("../../dtos/userDto"); // Ensure this is the correct import path
class IdentityUserOnboardedIntegrationEventHandler {
    constructor() {
        this.userService = new userService_1.UserService();
    }
    handle(event) {
        return __awaiter(this, void 0, void 0, function* () {
            console.log(event);
            if (!event.Id || !event.Email) {
                console.error('Missing user information in event:', event.Id);
                throw new Error('User information is incomplete in the event data');
            }
            console.log(`Handling event for user: ${event.UserId}, email: ${event.Email}`);
            try {
                const userDTO = new userDto_1.CreateUserDTO(event.UserId, event.Email, true, false, new Date(), new Date(), event.UserId);
                console.log(userDTO);
                const user = yield this.userService.getUserById(event.UserId);
                if (!user) {
                    yield this.userService.createUser(userDTO);
                }
            }
            catch (error) {
                throw new Error('Error creating user during eventual consistency: ' + error.message);
            }
        });
    }
}
exports.default = new IdentityUserOnboardedIntegrationEventHandler();
