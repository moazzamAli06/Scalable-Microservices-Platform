export class CreateResourceDTO {
    authorId!: string;
    title!: string;
    description!: string;
    documentUrl!: string;
    documentType!: string;
    category!: string;
    phase!: string;
    visibilityLevel!: string;
    isDeleted?: boolean;
    createdAt?: Date;
    modifiedAt?: Date;
    modifiedBy?: string;
}

export class UpdateResourceDTO {
    title?: string;
    description?: string;
    documentUrl?: string;
    documentType?: string;
    category?: string;
    phase?: string;
    visibilityLevel?: string;
    isDeleted?: boolean;
    modifiedAt?: Date;
    modifiedBy?: string;
}
