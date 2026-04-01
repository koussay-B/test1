export interface Company {
    id: number
    name: string
    logo?: string | null
    description?: string | null
    email?: string | null
    phone?: string | null
    website?: string | null
    address?: string | null
    isActive: boolean
    createdAt: string
    updatedAt?: string | null
}
