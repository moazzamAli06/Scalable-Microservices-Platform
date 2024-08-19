export class CreateUserDTO {
    userId! : string;
    email!: string;
    isActive?: boolean;
    isDelete?: boolean;
    createdAt?: Date;
    modifiedAt?: Date;
    modifiedBy?: string;
    constructor(
        userId: string,
        email: string,
        isActive?: boolean,
        isDelete?: boolean,
        createdAt?: Date,
        modifiedAt?: Date,
        modifiedBy?: string
    ) {
        this.userId = userId;
        this.email = email;
        this.isActive = isActive;
        this.isDelete = isDelete;
        this.createdAt = createdAt;
        this.modifiedAt = modifiedAt;
        this.modifiedBy = modifiedBy;
    }
}

export class UpdateUserDTO {
    userId! : string;
    email?: string;
    isActive?: boolean;
    isDelete?: boolean;
    modifiedAt?: Date;
    modifiedBy?: string;
    constructor(
        userId: string,
        email: string,
        isActive?: boolean,
        isDelete?: boolean,
        modifiedAt?: Date,
        modifiedBy?: string
    ) {
        this.userId = userId;
        this.email = email;
        this.isActive = isActive;
        this.isDelete = isDelete;
        this.modifiedAt = modifiedAt;
        this.modifiedBy = modifiedBy;
    }
}
