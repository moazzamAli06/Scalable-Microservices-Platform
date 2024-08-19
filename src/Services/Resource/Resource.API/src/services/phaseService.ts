import { Phase, IPhase } from '../models/phase';
import { CreatePhaseDTO, UpdatePhaseDTO } from '../dtos/phaseDto';

export class PhaseService {
    async createPhase(phaseDto: CreatePhaseDTO): Promise<IPhase> {
        const phase = new Phase(phaseDto);
        return phase.save();
    }

    async getPhaseById(id: string): Promise<IPhase | null> {
        return Phase.findById(id).exec();
    }
    async getPhases(): Promise<IPhase[] | null> {
        return Phase.find().exec();
    }
    async updatePhase(id: string, phaseDto: UpdatePhaseDTO): Promise<IPhase | null> {
        return Phase.findByIdAndUpdate(id, phaseDto, { new: true }).exec();
    }

    async deletePhase(id: string): Promise<IPhase | null> {
        return Phase.findByIdAndDelete(id).exec();
    }
}
