import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../environments/environment';
import { ApiResponse } from '../models/api-response.model';

@Injectable({
  providedIn: 'root'
})
export class ProjectAdminService {
  private apiUrl = `${environment.apiUrl}/projectadmin`;

  constructor(private http: HttpClient) {}

  // Talent Nexus - Search employees
  searchEmployees(name?: string, department?: string, availableOnly?: boolean): Observable<ApiResponse<any[]>> {
    let params = new HttpParams();
    if (name) params = params.set('name', name);
    if (department) params = params.set('department', department);
    if (availableOnly !== undefined) params = params.set('availableOnly', availableOnly.toString());
    
    return this.http.get<ApiResponse<any[]>>(`${this.apiUrl}/talent-nexus/employees`, { params });
  }

  // Assign employee to project
  assignEmployee(projectId: number, employeeId: number): Observable<ApiResponse<any>> {
    return this.http.post<ApiResponse<any>>(`${this.apiUrl}/talent-nexus/assign`, { projectId, employeeId });
  }

  // Unassign employee from project
  unassignEmployee(projectId: number, employeeId: number): Observable<ApiResponse<any>> {
    return this.http.post<ApiResponse<any>>(`${this.apiUrl}/talent-nexus/unassign`, { projectId, employeeId });
  }

  // Get employee projects
  getEmployeeProjects(employeeId: number): Observable<ApiResponse<any[]>> {
    return this.http.get<ApiResponse<any[]>>(`${this.apiUrl}/talent-nexus/employee/${employeeId}/projects`);
  }

  // Get pending requests
  getPendingRequests(): Observable<ApiResponse<any[]>> {
    return this.http.get<ApiResponse<any[]>>(`${this.apiUrl}/requests/pending`);
  }

  // Approve request
  approveRequest(requestId: number): Observable<ApiResponse<any>> {
    return this.http.post<ApiResponse<any>>(`${this.apiUrl}/requests/${requestId}/approve`, {});
  }

  // Reject request
  rejectRequest(requestId: number, rejectionReason: string): Observable<ApiResponse<any>> {
    return this.http.post<ApiResponse<any>>(`${this.apiUrl}/requests/${requestId}/reject`, { rejectionReason });
  }

  // Get WorkSphere data
  getWorkSphere(date: string): Observable<ApiResponse<any>> {
    return this.http.get<ApiResponse<any>>(`${this.apiUrl}/worksphere?date=${date}`);
  }

  // Get all projects
  getProjects(): Observable<ApiResponse<any[]>> {
    return this.http.get<ApiResponse<any[]>>(`${this.apiUrl}/projects`);
  }

  // Get project by ID
  getProjectById(projectId: number): Observable<ApiResponse<any>> {
    return this.http.get<ApiResponse<any>>(`${this.apiUrl}/projects/${projectId}`);
  }

  // Get project employees
  getProjectEmployees(projectId: number): Observable<ApiResponse<any[]>> {
    return this.http.get<ApiResponse<any[]>>(`${this.apiUrl}/projects/${projectId}/employees`);
  }
}
