export class CreateInterestDTO {
    title!: string;
    isActive?: boolean;
    constructor(title: string, isActive: boolean) {
        this.title = title;
        this.isActive = isActive;
    }
}

export class UpdateInterestDTO {
    title?: string;
    isActive?: boolean;
    constructor(title: string, isActive: boolean) {
        this.title = title;
        this.isActive = isActive;
    }
}
