import { Download, IDownload } from '../models/downloadHistory';
import { CreateDownloadDTO } from '../dtos/downloadHistoryDto';

export class DownloadService {
  async createDownload(downloadDto: CreateDownloadDTO): Promise<IDownload> {
    const download = new Download(downloadDto);
    return download.save();
  }

  async getDownloadByUserAndResource(userId: string, resourceId: string): Promise<IDownload | null> {
    return Download.findOne({ userId, resourceId }).exec();
  }

  async deleteDownload(id: string): Promise<IDownload | null> {
    return Download.findByIdAndDelete(id).exec();
  }
}
