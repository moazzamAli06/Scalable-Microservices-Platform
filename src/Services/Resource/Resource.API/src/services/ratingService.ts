import { Rating, IRating } from '../models/rating';
import { CreateRatingDTO } from '../dtos/ratingDto';

export class RatingService {
  async createRating(ratingDto: CreateRatingDTO): Promise<IRating> {
    const rating = new Rating(ratingDto);
    return rating.save();
  }

  async getRatingByUserAndResource(userId: string, resourceId: string): Promise<IRating | null> {
    return Rating.findOne({ userId, resourceId }).exec();
  }

  async deleteRating(id: string): Promise<IRating | null> {
    return Rating.findByIdAndDelete(id).exec();
  }
}
