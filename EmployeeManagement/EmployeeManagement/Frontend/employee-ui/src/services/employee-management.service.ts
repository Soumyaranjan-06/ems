import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';
import { Employee, Department } from '../models/employee.model';
import { ApiResponse } from '../models/api-response.model';
import { environment } from '../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class EmployeeManagementService {
  private apiUrl = `${environment.apiUrl}/employee`;

  constructor(private http: HttpClient) {}

  // Get all employees
  getAll(): Observable<Employee[]> {
    return this.http.get<ApiResponse<Employee[]>>(this.apiUrl).pipe(
      map(response => response.data)
    );
  }

  // Get employee by ID
  getById(id: number): Observable<Employee> {
    return this.http.get<ApiResponse<Employee>>(`${this.apiUrl}/${id}`).pipe(
      map(response => response.data)
    );
  }

  // Create employee
  create(formData: FormData): Observable<Employee> {
    return this.http.post<ApiResponse<Employee>>(this.apiUrl, formData).pipe(
      map(response => response.data)
    );
  }

  // Update employee
  update(id: number, formData: FormData): Observable<Employee> {
    return this.http.put<ApiResponse<Employee>>(`${this.apiUrl}/${id}`, formData).pipe(
      map(response => response.data)
    );
  }

  // Delete employee
  delete(id: number): Observable<any> {
    return this.http.delete<ApiResponse<any>>(`${this.apiUrl}/${id}`).pipe(
      map(response => response.data)
    );
  }

  // Get departments
  getDepartments(): Observable<Department[]> {
    return this.http.get<ApiResponse<Department[]>>(`${this.apiUrl}/departments`).pipe(
      map(response => response.data)
    );
  }
}
