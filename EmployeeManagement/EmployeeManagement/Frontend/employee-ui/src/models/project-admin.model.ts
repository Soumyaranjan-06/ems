/**
 * Project Admin Models
 */

export interface ProjectAdmin {
  id: number;
  name: string;
  email: string;
  isActive: boolean;
  createdAt: string;
  updatedAt: string | null;
}

export interface CreateProjectAdminDto {
  name: string;
  email: string;
  password: string;
}

export interface UpdateProjectAdminDto {
  name?: string;
  email?: string;
  password?: string;
}
