import { Request, Response } from 'express';
import { RatingService } from '../services/ratingService';
import { CreateRatingDTO } from '../dtos/ratingDto';

export class RatingController {
  private ratingService: RatingService = new RatingService();

  async createRating(req: Request, res: Response): Promise<Response> {
    const ratingDto: CreateRatingDTO = req.body;
    const rating = await this.ratingService.createRating(ratingDto);
    return res.status(201).json(rating);
  }

  async getRatingByUserAndResource(req: Request, res: Response): Promise<Response> {
    const { userId, resourceId } = req.params;
    const rating = await this.ratingService.getRatingByUserAndResource(userId, resourceId);
    if (!rating) return res.status(404).json({ message: 'Rating not found' });
    return res.status(200).json(rating);
  }

  async deleteRating(req: Request, res: Response): Promise<Response> {
    const { id } = req.params;
    const rating = await this.ratingService.deleteRating(id);
    if (!rating) return res.status(404).json({ message: 'Rating not found' });
    return res.status(204).send();
  }
}
