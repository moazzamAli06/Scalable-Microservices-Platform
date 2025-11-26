import { Request, Response } from 'express';
import { UserService } from '../services/userService';
import { CreateUserDTO, UpdateUserDTO } from '../dtos/userDto';

export class UserController {
    private userService: UserService = new UserService();

    async createUser(req: Request, res: Response): Promise<Response> {
        const userDto: CreateUserDTO = req.body;
        const user = await this.userService.createUser(userDto);
        return res.status(201).json(user);
    }

    async getUserById(req: Request, res: Response): Promise<Response> {
        const { id } = req.params;
        const user = await this.userService.getUserById(id);
        if (!user) return res.status(404).json({ message: 'User not found' });
        return res.status(200).json(user);
    }

    async updateUser(req: Request, res: Response): Promise<Response> {
        const { id } = req.params;
        const userDto: UpdateUserDTO = req.body;
        const user = await this.userService.updateUser(id, userDto);
        if (!user) return res.status(404).json({ message: 'User not found' });
        return res.status(200).json(user);
    }

    async deleteUser(req: Request, res: Response): Promise<Response> {
        const { id } = req.params;
        const user = await this.userService.deleteUser(id);
        if (!user) return res.status(404).json({ message: 'User not found' });
        return res.status(204).send();
    }
    async getAllUsers(req: Request, res: Response): Promise<Response> {
        //console.log('getUsers');
        const users = await this.userService.getAllUsers();
        return res.status(200).json(users);
    }
}
