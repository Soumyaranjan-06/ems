/**
 * Leave Application Models
 * For leave management system
 */

export interface LeaveApplication {
  id: number;
  employeeId: number;
  employeeName: string;
  employeeEmail: string;
  departmentName: string;
  fromDate: string;
  toDate: string;
  reason: string;
  status: 'Pending' | 'Approved' | 'Rejected' | 'Auto-Approved';
  appliedAt: string;
  approvedBy: number | null;
  approverName: string | null;
  approvedAt: string | null;
  // Alternative field names that backend might use
  ApproverName?: string | null;
  managerName?: string | null;
  ManagerName?: string | null;
}

export interface ApplyLeaveRequest {
  fromDate: string; // YYYY-MM-DD format
  toDate: string;   // YYYY-MM-DD format
  reason: string;
}

export interface ApproveRejectLeaveRequest {
  action: 'Approve' | 'Reject';
}
