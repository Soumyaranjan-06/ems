import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../environments/environment';
import { ApiResponse } from '../models/api-response.model';
import { Project } from '../models/project.model';
import { ProjectRequest } from '../models/project-request.model';

@Injectable({
  providedIn: 'root'
})
export class EmployeeProjectService {
  private apiUrl = `${environment.apiUrl}/employee/projects`;

  constructor(private http: HttpClient) {}

  // Get available projects
  getAvailableProjects(): Observable<ApiResponse<Project[]>> {
    return this.http.get<ApiResponse<Project[]>>(`${this.apiUrl}/available`);
  }

  // Get my projects
  getMyProjects(): Observable<ApiResponse<Project[]>> {
    return this.http.get<ApiResponse<Project[]>>(`${this.apiUrl}/my-projects`);
  }

  // Submit single project request
  submitRequest(projectId: number, requestMessage: string): Observable<ApiResponse<ProjectRequest>> {
    return this.http.post<ApiResponse<ProjectRequest>>(`${this.apiUrl}/request`, { projectId, requestMessage });
  }

  // Submit multiple project requests
  submitMultipleRequests(projectIds: number[], requestMessage: string): Observable<ApiResponse<ProjectRequest[]>> {
    return this.http.post<ApiResponse<ProjectRequest[]>>(`${this.apiUrl}/request-multiple`, { projectIds, requestMessage });
  }

  // Get my requests
  getMyRequests(): Observable<ApiResponse<ProjectRequest[]>> {
    return this.http.get<ApiResponse<ProjectRequest[]>>(`${this.apiUrl}/my-requests`);
  }

  // Get pending requests
  getPendingRequests(): Observable<ApiResponse<ProjectRequest[]>> {
    return this.http.get<ApiResponse<ProjectRequest[]>>(`${this.apiUrl}/my-requests/pending`);
  }

  // Get request by ID
  getRequestById(requestId: number): Observable<ApiResponse<ProjectRequest>> {
    return this.http.get<ApiResponse<ProjectRequest>>(`${this.apiUrl}/request/${requestId}`);
  }
}
