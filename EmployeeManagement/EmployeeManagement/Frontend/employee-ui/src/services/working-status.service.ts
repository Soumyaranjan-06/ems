import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';
import { WorkingStatus, CreateStatusRequest, UpdateStatusRequest } from '../models/working-status.model';
import { ApiResponse } from '../models/api-response.model';
import { environment } from '../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class WorkingStatusService {
  private apiUrl = `${environment.apiUrl}/workingstatus`;

  constructor(private http: HttpClient) {}

  // Get my working status
  getMyStatus(date?: string): Observable<WorkingStatus> {
    const url = date 
      ? `${this.apiUrl}/my-status?date=${date}`
      : `${this.apiUrl}/my-status`;
    return this.http.get<ApiResponse<WorkingStatus>>(url).pipe(
      map(response => response.data)
    );
  }

  // Update my working status
  updateMyStatus(data: { status: string; date: string; remarks?: string }): Observable<WorkingStatus> {
    return this.http.post<ApiResponse<WorkingStatus>>(`${this.apiUrl}/my-status`, data).pipe(
      map(response => response.data)
    );
  }

  // Get team working status (Managers see reportees, Associates see team members)
  getMyTeamStatus(date?: string): Observable<WorkingStatus[]> {
    const url = date 
      ? `${this.apiUrl}/my-team?date=${date}`
      : `${this.apiUrl}/my-team`;
    
    console.log('🌐 Fetching team working status from:', url);
    
    return this.http.get<ApiResponse<WorkingStatus[]>>(url).pipe(
      map(response => {
        console.log('📥 Team working status response:', response);
        if (response.data && Array.isArray(response.data)) {
          console.log('✅ Received', response.data.length, 'team statuses');
          return response.data;
        }
        return [];
      })
    );
  }

  // Admin: Get all statuses (today by default)
  getAll(): Observable<WorkingStatus[]> {
    return this.http.get<ApiResponse<WorkingStatus[]>>(this.apiUrl).pipe(
      map(response => response.data)
    );
  }

  // Admin: Get statuses by date
  getByDate(date: string): Observable<WorkingStatus[]> {
    return this.http.get<ApiResponse<WorkingStatus[]>>(`${this.apiUrl}/by-date?date=${date}`).pipe(
      map(response => response.data)
    );
  }

  // Get employee status (for specific employee)
  getEmployeeStatus(employeeId: number, date?: string): Observable<WorkingStatus> {
    const url = date 
      ? `${this.apiUrl}/employee/${employeeId}?date=${date}`
      : `${this.apiUrl}/employee/${employeeId}`;
    return this.http.get<ApiResponse<WorkingStatus>>(url).pipe(
      map(response => response.data)
    );
  }

  // Create status (Admin only)
  create(data: CreateStatusRequest): Observable<WorkingStatus> {
    return this.http.post<ApiResponse<WorkingStatus>>(this.apiUrl, data).pipe(
      map(response => response.data)
    );
  }

  // Update status (Admin only)
  update(id: number, data: UpdateStatusRequest): Observable<WorkingStatus> {
    return this.http.put<ApiResponse<WorkingStatus>>(`${this.apiUrl}/${id}`, data).pipe(
      map(response => response.data)
    );
  }

  // Delete status (Admin only)
  delete(id: number): Observable<any> {
    return this.http.delete<ApiResponse<any>>(`${this.apiUrl}/${id}`).pipe(
      map(response => response.data)
    );
  }
}
