import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';
import { Admin, AdminCreateRequest, AdminUpdateRequest } from '../models/admin.model';
import { ApiResponse } from '../models/api-response.model';
import { environment } from '../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class AdminService {
  private apiUrl = `${environment.apiUrl}/admin`;

  constructor(private http: HttpClient) {}

  // Get all admins
  getAll(): Observable<Admin[]> {
    return this.http.get<ApiResponse<Admin[]>>(this.apiUrl).pipe(
      map(response => response.data)
    );
  }

  // Get admin by ID
  getById(id: number): Observable<Admin> {
    return this.http.get<ApiResponse<Admin>>(`${this.apiUrl}/${id}`).pipe(
      map(response => response.data)
    );
  }

  // Create admin
  create(admin: AdminCreateRequest): Observable<Admin> {
    return this.http.post<ApiResponse<Admin>>(this.apiUrl, admin).pipe(
      map(response => response.data)
    );
  }

  // Update admin
  update(id: number, admin: AdminUpdateRequest): Observable<Admin> {
    return this.http.put<ApiResponse<Admin>>(`${this.apiUrl}/${id}`, admin).pipe(
      map(response => response.data)
    );
  }

  // Delete admin
  delete(id: number): Observable<any> {
    return this.http.delete<ApiResponse<any>>(`${this.apiUrl}/${id}`).pipe(
      map(response => response.data)
    );
  }
}
