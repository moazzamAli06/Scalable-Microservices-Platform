const UserDTO = require('../dtos/userDTO');
const UserService = require('../services/userService');

//exports.createUser = async (req, res) => {
//    try {
//        const { email } = req.body;
//        const userDTO = new UserDTO(null, email, new Date(), new Date());
//        const newUser = await UserService.createUser(userDTO);
//        res.status(201).json(newUser);
//    } catch (error) {
//        res.status(500).json({ message: error.message });
//    }
//};

exports.getUserById = async (req, res) => {
    try {
        const userId = req.params.id;
        const user = await UserService.getUserById(userId);
        if (user) {
            res.json(user);
        } else {
            res.status(404).json({ message: 'User not found' });
        }
    } catch (error) {
        res.status(500).json({ message: error.message });
    }
};

//exports.updateUser = async (req, res) => {
//    try {
//        const userId = req.params.id;
//         const { email } = req.body;
//        const userDTO = new UserDTO(null, email, new Date(), new Date());
//        const updatedUser = await UserService.updateUser(userDTO);
//        if (updatedUser) {
//            res.json(updatedUser);
//        } else {
//            res.status(404).json({ message: 'User not found' });
//        }
//    } catch (error) {
//        res.status(500).json({ message: error.message });
//    }
//};

//exports.deleteUser = async (req, res) => {
//    try {
//        const userId = req.params.id;
//        const result = await UserService.deleteUser(userId);
//        if (result) {
//            res.status(200).json({ message: 'User deleted' });
//        } else {
//            res.status(404).json({ message: 'User not found' });
//        }
//    } catch (error) {
//        res.status(500).json({ message: error.message });
//    }
//};

exports.getAllUsers = async (req, res) => {
    try {
        console.log('entered in controller');
        const users = await UserService.getAllUsers();
        res.json(users);
    } catch (error) {
        res.status(500).json({ message: error.message });
    }
};
