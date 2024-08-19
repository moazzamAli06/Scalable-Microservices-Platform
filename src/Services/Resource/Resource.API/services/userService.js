// src/services/userService.js

const User = require('../models/applicationUser');
const UserDTO = require('../dtos/userDTO');

exports.createUser = async (userDTO) => {
    try {
        console.log(`user DTO information:${userDTO}`);
        console.log(userDTO);
        // Create a new User instance with the correct properties
        const newUser = new User({
            _id: userDTO.userId,   // Directly assign the id to _id
            email: userDTO.email,
            createdAt: userDTO.createdAt,
            modifiedAt: userDTO.modifiedAt,
            modifiedBy: userDTO.modifiedBy,
            isActive: userDTO.isActive,
            isDeleted: userDTO.isDeleted,
        });
        console.log(newUser);
        const user = new User(newUser);
        return await user.save();
    } catch (error) {
        throw new Error('Error creating user: ' + error.message);
    }
};

exports.getUserById = async (id) => {
    try {
        return await User.findById(id);
    } catch (error) {
        throw new Error('Error fetching user: ' + error.message);
    }
};

exports.updateUser = async (id, userDTO) => {
    try {
        return await User.findByIdAndUpdate(id, userDTO, { new: true });
    } catch (error) {
        throw new Error('Error updating user: ' + error.message);
    }
};

exports.deleteUser = async (id) => {
    try {
        return await User.findByIdAndDelete(id);
    } catch (error) {
        throw new Error('Error deleting user: ' + error.message);
    }
};

exports.getAllUsers = async () => {
    try {
        return await User.find();
    } catch (error) {
        throw new Error('Error fetching users: ' + error.message);
    }
};
