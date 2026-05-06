import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';
import { LeaveApplication, ApplyLeaveRequest, ApproveRejectLeaveRequest } from '../models/leave.model';
import { ApiResponse } from '../models/api-response.model';
import { environment } from '../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class LeaveService {
  private apiUrl = `${environment.apiUrl}/leaveapplication`;

  constructor(private http: HttpClient) {}

  // Apply for leave
  applyLeave(fromDate: string, toDate: string, reason: string): Observable<LeaveApplication> {
    return this.http.post<ApiResponse<LeaveApplication>>(`${this.apiUrl}/apply`, {
      fromDate,
      toDate,
      reason
    }).pipe(
      map(response => response.data)
    );
  }

  // Approve leave (Manager only)
  approveLeave(leaveId: number): Observable<LeaveApplication> {
    return this.http.post<ApiResponse<LeaveApplication>>(
      `${this.apiUrl}/${leaveId}/approve`,
      { action: 'Approve' }
    ).pipe(
      map(response => response.data)
    );
  }

  // Reject leave (Manager only)
  rejectLeave(leaveId: number): Observable<LeaveApplication> {
    return this.http.post<ApiResponse<LeaveApplication>>(
      `${this.apiUrl}/${leaveId}/reject`,
      { action: 'Reject' }
    ).pipe(
      map(response => response.data)
    );
  }

  // Get leave history (own leaves)
  getHistory(): Observable<LeaveApplication[]> {
    return this.http.get<ApiResponse<any[]>>(`${this.apiUrl}/history`).pipe(
      map(response => {
        // Map response to ensure approverName is populated
        return response.data.map(leave => ({
          ...leave,
          // Handle different possible field names from backend
          approverName: leave.approverName || leave.ApproverName || leave.managerName || leave.ManagerName || null
        }));
      })
    );
  }

  // Get pending approvals (Manager only)
  getPendingApprovals(): Observable<LeaveApplication[]> {
    return this.http.get<ApiResponse<LeaveApplication[]>>(`${this.apiUrl}/pending`).pipe(
      map(response => response.data)
    );
  }

  // Get team leave status (Manager/Admin only)
  // For Managers: Returns reportees' leave applications
  getTeamLeaveStatus(): Observable<LeaveApplication[]> {
    console.log('🌐 Fetching team leave status from:', `${this.apiUrl}/team`);
    
    return this.http.get<ApiResponse<LeaveApplication[]>>(`${this.apiUrl}/team`).pipe(
      map(response => {
        console.log('📥 Team leave status response:', response);
        if (response.data && Array.isArray(response.data)) {
          console.log('✅ Received', response.data.length, 'leave applications');
          return response.data;
        }
        return [];
      })
    );
  }

  // Get leave by ID
  getById(leaveId: number): Observable<LeaveApplication> {
    return this.http.get<ApiResponse<LeaveApplication>>(`${this.apiUrl}/${leaveId}`).pipe(
      map(response => response.data)
    );
  }

  // Helper: Format date to YYYY-MM-DD
  formatDate(date: Date): string {
    return date.toISOString().split('T')[0];
  }

  // Helper: Calculate number of days
  calculateDays(fromDate: string, toDate: string): number {
    const from = new Date(fromDate);
    const to = new Date(toDate);
    const diffTime = Math.abs(to.getTime() - from.getTime());
    const diffDays = Math.ceil(diffTime / (1000 * 60 * 60 * 24));
    return diffDays + 1; // Include both start and end date
  }
}
