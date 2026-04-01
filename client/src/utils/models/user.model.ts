export interface User {
    id?: number
    userName: string
    email: string
    role: string
    imageUrl?: string | null
    phoneNumber?: string | null
    companyId?: number | null
}

export interface UserListItem {
    id: number
    userName: string
    email: string
    phoneNumber?: string | null
    imageUrl?: string | null
    role: string
    isActive: boolean
    companyId?: number | null
    companyName?: string | null
    companyLogo?: string | null
}
