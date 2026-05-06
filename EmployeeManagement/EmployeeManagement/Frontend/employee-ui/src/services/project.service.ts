import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../environments/environment';
import { 
  Project, 
  CreateProjectDto, 
  UpdateProjectDto, 
  AssignEmployeeDto, 
  UnassignEmployeeDto,
  ProjectEmployee 
} from '../models/project.model';
import { ApiResponse } from '../models/api-response.model';

@Injectable({
  providedIn: 'root'
})
export class ProjectService {
  private apiUrl = `${environment.apiUrl}/project`;

  constructor(private http: HttpClient) {}

  // Get all projects
  getAll(): Observable<ApiResponse<Project[]>> {
    return this.http.get<ApiResponse<Project[]>>(this.apiUrl);
  }

  // Get project by ID
  getById(id: number): Observable<ApiResponse<Project>> {
    return this.http.get<ApiResponse<Project>>(`${this.apiUrl}/${id}`);
  }

  // Create project
  create(project: CreateProjectDto): Observable<ApiResponse<Project>> {
    return this.http.post<ApiResponse<Project>>(this.apiUrl, project);
  }

  // Update project
  update(id: number, project: UpdateProjectDto): Observable<ApiResponse<Project>> {
    return this.http.put<ApiResponse<Project>>(`${this.apiUrl}/${id}`, project);
  }

  // Delete project (soft delete)
  delete(id: number): Observable<ApiResponse<any>> {
    return this.http.delete<ApiResponse<any>>(`${this.apiUrl}/${id}`);
  }

  // Get project employees
  getProjectEmployees(projectId: number): Observable<ApiResponse<ProjectEmployee[]>> {
    return this.http.get<ApiResponse<ProjectEmployee[]>>(`${this.apiUrl}/${projectId}/employees`);
  }

  // Assign employee to project
  assignEmployee(dto: AssignEmployeeDto): Observable<ApiResponse<any>> {
    return this.http.post<ApiResponse<any>>(`${this.apiUrl}/assign`, dto);
  }

  // Unassign employee from project
  unassignEmployee(dto: UnassignEmployeeDto): Observable<ApiResponse<any>> {
    return this.http.post<ApiResponse<any>>(`${this.apiUrl}/unassign`, dto);
  }

  // Get all project admins
  getProjectAdmins(): Observable<ApiResponse<any[]>> {
    return this.http.get<ApiResponse<any[]>>(`${this.apiUrl}/project-admins`);
  }

  // Create project admin
  createProjectAdmin(data: any): Observable<ApiResponse<any>> {
    return this.http.post<ApiResponse<any>>(`${this.apiUrl}/project-admins`, data);
  }
}
