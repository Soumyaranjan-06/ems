/**
 * Project Models
 */

export interface Project {
  id: number;
  name: string;
  description: string;
  projectAdminId: number;
  projectAdminName?: string;
  startDate: string;
  endDate: string;
  status: 'Active' | 'Inactive' | 'Completed';
  isActive: boolean;
  employeeCount?: number;
  createdAt: string;
  updatedAt: string | null;
  employees?: ProjectEmployee[];
}

export interface ProjectEmployee {
  employeeId: number;
  employeeName: string;
  employeeEmail: string;
  departmentName: string;
  profileImageUrl: string | null;
  assignedAt: string;
}

export interface CreateProjectDto {
  name: string;
  description: string;
  projectAdminId: number;
  startDate: string;
  endDate: string;
  status: 'Active' | 'Inactive' | 'Completed';
}

export interface UpdateProjectDto {
  name?: string;
  description?: string;
  startDate?: string;
  endDate?: string;
  status?: 'Active' | 'Inactive' | 'Completed';
}

export interface AssignEmployeeDto {
  projectId: number;
  employeeId: number;
}

export interface UnassignEmployeeDto {
  projectId: number;
  employeeId: number;
}
