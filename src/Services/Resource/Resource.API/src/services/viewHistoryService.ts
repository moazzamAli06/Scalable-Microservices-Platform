import { History, IHistory } from '../models/viewHistory';
import { CreateHistoryDTO } from '../dtos/viewHistoryDto';

export class HistoryService {
  async createHistory(historyDto: CreateHistoryDTO): Promise<IHistory> {
    const history = new History(historyDto);
    return history.save();
  }

  async getHistoryByUserAndResource(userId: string, resourceId: string): Promise<IHistory | null> {
    return History.findOne({ userId, resourceId }).exec();
  }

  async deleteHistory(id: string): Promise<IHistory | null> {
    return History.findByIdAndDelete(id).exec();
  }
}
