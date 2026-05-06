/**
 * Employee Model - 3 Role System
 * Aligned with backend API structure
 * Removed: designation, documents, managerId, managerName
 * Added: assignedProjects
 */

export interface Employee {
  id: number;
  name: string;
  email: string;
  password?: string; // Password for employee login (not returned in GET requests)
  salary: number;
  profileImageUrl: string | null;
  departmentId: number;
  departmentName: string;
  isActive: boolean;
  createdAt?: string;
  updatedAt?: string | null;
  assignedProjects?: EmployeeProject[];
}

export interface EmployeeProject {
  projectId: number;
  projectName: string;
  projectDescription: string;
  assignedAt: string;
}

export interface Department {
  id: number;
  name: string;
}

export interface CreateEmployeeRequest {
  name: string;
  email: string;
  password: string; // Required when creating employee
  salary: number;
  departmentId: number;
  profileImage?: File; // File upload
}

export interface UpdateEmployeeRequest {
  name: string;
  email: string;
  password?: string; // Optional when updating - only update if provided
  salary: number;
  departmentId: number;
  profileImage?: File; // File upload
}
