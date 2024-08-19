import { User, IUser } from '../models/user';
import { CreateUserDTO, UpdateUserDTO } from '../dtos/userDto';

export class UserService {
    async createUser(userDto: CreateUserDTO): Promise<IUser> {
        const newUser = new User({
            _id: userDto.userId,   // Directly assign the id to _id
            email: userDto.email,
            createdAt: userDto.createdAt,
            modifiedAt: userDto.modifiedAt,
            modifiedBy: userDto.modifiedBy,
            isActive: userDto.isActive,
            isDeleted: userDto.isDelete,
        });
        return newUser.save();
    }

    async getUserById(id: string): Promise<IUser | null> {
        return User.findById(id).exec();
    }

    async updateUser(id: string, userDto: UpdateUserDTO): Promise<IUser | null> {
        return User.findByIdAndUpdate(id, userDto, { new: true }).exec();
    }

    async deleteUser(id: string): Promise<IUser | null> {
        return User.findByIdAndDelete(id).exec();
    }

    async getAllUsers(): Promise<IUser[] | null> {
        return User.find().exec();
    }
}
