export interface User {
    id: number,
    username: string,
    status: UserStatus,
    totalReviews: number,
}

export enum UserStatus {
    Active = 'Active',
    Inactive = 'Inactive'
}