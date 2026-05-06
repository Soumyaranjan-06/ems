/**
 * Project Request Models
 */

export interface ProjectRequest {
  id: number;
  employeeId: number;
  employeeName: string;
  employeeEmail: string;
  departmentName: string;
  projectId: number;
  projectName: string;
  projectDescription: string;
  status: 'Pending' | 'Approved' | 'Rejected';
  requestMessage: string;
  requestedAt: string;
  reviewedBy: number | null;
  reviewedByName: string | null;
  reviewedAt: string | null;
  rejectionReason: string | null;
}

export interface CreateProjectRequestDto {
  projectId: number;
  requestMessage: string;
}

export interface CreateMultipleProjectRequestsDto {
  projectIds: number[];
  requestMessage: string;
}

export interface ApproveProjectRequestDto {
  requestId: number;
}

export interface RejectProjectRequestDto {
  requestId: number;
  rejectionReason: string;
}
