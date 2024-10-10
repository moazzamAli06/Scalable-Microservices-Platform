import { Interest, IInterest } from '../models/interest';
import { CreateInterestDTO, UpdateInterestDTO } from '../dtos/interestDto';

export class InterestService {
    async createInterest(interestDto: CreateInterestDTO): Promise<IInterest> {
        const interest = new Interest(interestDto);
        return interest.save();
    }

    async getInterestById(id: string): Promise<IInterest | null> {
        return Interest.findById(id).exec();
    }
    async getInterestByTitle(title: string): Promise<IInterest | null> {
        return Interest.findOne({ title: title }).exec();
    }
    async getInterests(): Promise<IInterest[] | null> {
        return Interest.find().exec();
    }
    async updateInterest(id: string, interestDto: UpdateInterestDTO): Promise<IInterest | null> {
        return Interest.findByIdAndUpdate(id, interestDto, { new: true }).exec();
    }

    async deleteInterest(id: string): Promise<IInterest | null> {
        return Interest.findByIdAndDelete(id).exec();
    }
}
