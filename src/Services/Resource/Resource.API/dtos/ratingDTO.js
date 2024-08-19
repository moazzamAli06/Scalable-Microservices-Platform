class RatingDTO {
    constructor(userId, resourceId, rating, createdAt = new Date(), modifiedAt = new Date(), modifiedBy, isActive = true, isDeleted = false) {
        this.userId = userId;
        this.resourceId = resourceId;
        this.rating = rating;
        this.createdAt = createdAt;
        this.modifiedAt = modifiedAt;
    }
}

module.exports = RatingDTO;
