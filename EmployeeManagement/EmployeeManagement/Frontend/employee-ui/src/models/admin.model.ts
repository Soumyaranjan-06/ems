/**
 * Admin Model
 * Represents an administrator in the system
 * Aligned with backend API structure
 */

export interface Admin {
  id: number;
  name: string;
  email: string;
  createdAt: string;
  updatedAt: string | null;
}

export interface AdminCreateRequest {
  name: string;
  email: string;
  password: string;
}

export interface AdminUpdateRequest {
  name?: string;
  email?: string;
  password?: string; // Optional - only update if provided
}
