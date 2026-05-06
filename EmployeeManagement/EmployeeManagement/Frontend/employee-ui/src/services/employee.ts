import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';

// Employee Model
export interface EmployeeInfo {
  id?: number;
  name: string;
  email: string;
  passwordHash?: string;
  salary: number;
  departmentId: number;
  departmentName?: string;
  profileImage?: string;
  documents?: string[];
}

@Injectable({
  providedIn: 'root'
})
export class EmployeeService {

  // Change this URL to your backend API
  private apiUrl = 'https://localhost:7046/api/employee';
  private baseUrl = 'https://localhost:7046'; // Base URL for file paths

  constructor(private http: HttpClient) {}

  // Helper method to convert relative paths to full URLs
  private transformEmployeeData(employee: any): EmployeeInfo {
    // Handle different property names from backend
    const profileImagePath = employee.profileImage || employee.profileImageUrl || employee.ProfileImage || employee.ProfileImageUrl;
    const documentsPath = employee.documents || employee.documentUrls || employee.Documents || employee.DocumentUrls;
    
    console.log('🔍 Transforming employee:', {
      name: employee.name,
      rawProfileImage: profileImagePath,
      rawDocuments: documentsPath
    });
    
    return {
      ...employee,
      profileImage: profileImagePath ? this.getFullUrl(profileImagePath) : undefined,
      documents: this.parseDocuments(documentsPath)
    };
  }

  // Helper method to parse documents (handles string or array)
  private parseDocuments(docs: any): string[] {
    if (!docs) return [];
    
    // If already an array
    if (Array.isArray(docs)) {
      return docs.map(doc => this.getFullUrl(doc));
    }
    
    // If string, try to parse as JSON
    if (typeof docs === 'string') {
      try {
        const parsed = JSON.parse(docs);
        if (Array.isArray(parsed)) {
          return parsed.map(doc => this.getFullUrl(doc));
        }
      } catch (e) {
        // Not JSON, might be comma-separated
        if (docs.includes(',')) {
          return docs.split(',').map(doc => this.getFullUrl(doc.trim()));
        }
        // Single document
        return [this.getFullUrl(docs)];
      }
    }
    
    return [];
  }

  // Helper method to get full URL
  private getFullUrl(path: string): string {
    if (!path) return '';
    // If already a full URL, return as is
    if (path.startsWith('http://') || path.startsWith('https://')) {
      return path;
    }
    // If starts with /, remove it to avoid double slashes
    const cleanPath = path.startsWith('/') ? path.substring(1) : path;
    return `${this.baseUrl}/${cleanPath}`;
  }

  // GET all employees
  getEmployees(): Observable<EmployeeInfo[]> {
    console.log('🌐 Fetching employees from:', this.apiUrl);
    return this.http.get<EmployeeInfo[]>(this.apiUrl).pipe(
      map(employees => {
        console.log('📥 Raw API response:', employees);
        if (employees.length > 0) {
          console.log('📥 First employee raw data:', employees[0]);
        }
        const transformed = employees.map(emp => this.transformEmployeeData(emp));
        console.log('🔄 Transformed employees:', transformed);
        if (transformed.length > 0) {
          console.log('🔄 First employee transformed:', transformed[0]);
        }
        return transformed;
      })
    );
  }

  // GET employee by id
  getEmployeeById(id: number): Observable<EmployeeInfo> {
    return this.http.get<EmployeeInfo>(`${this.apiUrl}/${id}`).pipe(
      map(emp => this.transformEmployeeData(emp))
    );
  }

  // CREATE employee
 createEmployee(employee: EmployeeInfo, profileImage: File | null, documents: File[]): Observable<any> {
  const formData = new FormData();

  formData.append('Name', employee.name);
  formData.append('Email', employee.email);
  if (employee.passwordHash) {
    formData.append('PasswordHash', employee.passwordHash);
  }
  formData.append('Salary', employee.salary.toString());
  formData.append('DepartmentId', employee.departmentId.toString());

  if (profileImage) {
    formData.append('profileImage', profileImage);
  }

  documents.forEach(file => {
    formData.append('documents', file);
  });

  return this.http.post(this.apiUrl, formData);
}

 updateEmployee(id: number, employee: EmployeeInfo, profileImage: File | null, documents: File[]): Observable<any> {
  const formData = new FormData();

  formData.append('Name', employee.name);
  formData.append('Email', employee.email);
  // Only include passwordHash if it's provided (not empty)
  if (employee.passwordHash && employee.passwordHash.trim() !== '') {
    formData.append('PasswordHash', employee.passwordHash);
  }
  formData.append('Salary', employee.salary.toString());
  formData.append('DepartmentId', employee.departmentId.toString());

  if (profileImage) {
    formData.append('profileImage', profileImage);
  }

  documents.forEach(file => {
    formData.append('documents', file);
  });

  return this.http.put(`${this.apiUrl}/${id}`, formData);
}

  // DELETE employee
  deleteEmployee(id: number): Observable<any> {
    return this.http.delete(`${this.apiUrl}/${id}`);
  }
getDepartments() {
  return this.http.get<any[]>(`${this.apiUrl}/departments`);
}
}