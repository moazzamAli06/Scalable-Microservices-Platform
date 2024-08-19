export class CreateCategoryDTO {
    title!: string;
    isActive?: boolean;
}

export class UpdateCategoryDTO {
    title?: string;
    isActive?: boolean;
}
