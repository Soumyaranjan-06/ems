import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { EmployeeManagementService } from '../../services/employee-management.service';
import { Employee, Department } from '../../models/employee.model';
import { ToastrService } from 'ngx-toastr';

@Component({
  selector: 'app-employee-management',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './employee-management.component.html',
  styleUrls: ['./employee-management.component.css']
})
export class EmployeeManagementComponent implements OnInit {
  employees: Employee[] = [];
  departments: Department[] = [];
  
  showForm = false;
  isEditMode = false;
  isLoading = false;
  showPassword = false; // For password visibility toggle

  newEmployee: any = {
    name: '',
    email: '',
    password: '',
    salary: 0,
    departmentId: 0
  };

  selectedProfileImage: File | null = null;
  profileImagePreview: string | null = null;

  constructor(
    private employeeService: EmployeeManagementService,
    private toastr: ToastrService
  ) {}

  ngOnInit(): void {
    this.loadEmployees();
    this.loadDepartments();
  }

  loadEmployees(): void {
    this.employeeService.getAll().subscribe({
      next: (data) => {
        this.employees = data;
      },
      error: (err) => {
        this.toastr.error('Failed to load employees', 'Error');
        console.error(err);
      }
    });
  }

  loadDepartments(): void {
    console.log('Loading departments from API...');
    this.employeeService.getDepartments().subscribe({
      next: (data) => {
        console.log('Departments loaded:', data);
        this.departments = data;
        if (this.departments.length === 0) {
          this.toastr.warning('No departments found in database', 'Warning');
        }
      },
      error: (err) => {
        console.error('Failed to load departments:', err);
        this.toastr.error('Failed to load departments. Using fallback list.', 'Error');
        // Fallback to hardcoded departments if API fails
        this.departments = [
          { id: 1, name: 'IT' },
          { id: 2, name: 'HR' },
          { id: 3, name: 'Finance' },
          { id: 4, name: 'Sales' },
          { id: 5, name: 'Marketing' }
        ];
      }
    });
  }



  openAddForm(): void {
    this.showForm = true;
    this.isEditMode = false;
    this.resetForm();
  }

  openEditForm(employee: Employee): void {
    this.showForm = true;
    this.isEditMode = true;
    this.newEmployee = { ...employee, password: '' }; // Don't populate password for security
    this.profileImagePreview = employee.profileImageUrl;
  }

  closeForm(): void {
    this.showForm = false;
    this.resetForm();
  }

  resetForm(): void {
    this.newEmployee = {
      name: '',
      email: '',
      password: '',
      salary: 0,
      departmentId: 0
    };
    this.selectedProfileImage = null;
    this.profileImagePreview = null;
    this.showPassword = false;
  }

  togglePasswordVisibility(): void {
    this.showPassword = !this.showPassword;
  }

  onProfileImageSelect(event: any): void {
    const file = event.target.files[0];
    if (file) {
      this.selectedProfileImage = file;
      const reader = new FileReader();
      reader.onload = (e: any) => {
        this.profileImagePreview = e.target.result;
      };
      reader.readAsDataURL(file);
    }
  }



  saveEmployee(): void {
    // Validation
    if (!this.newEmployee.name || !this.newEmployee.email || !this.newEmployee.departmentId) {
      this.toastr.error('Please fill all required fields', 'Validation Error');
      return;
    }

    // Password validation
    if (!this.isEditMode && !this.newEmployee.password) {
      this.toastr.error('Password is required for new employees', 'Validation Error');
      return;
    }

    if (this.newEmployee.password && this.newEmployee.password.length < 6) {
      this.toastr.error('Password must be at least 6 characters', 'Validation Error');
      return;
    }

    // Debug: Check authentication and authorization
    const token = localStorage.getItem('accessToken');
    const userStr = localStorage.getItem('currentUser');
    
    console.log('🔐 Authentication Check:');
    console.log('  - Token exists:', !!token);
    console.log('  - User data exists:', !!userStr);
    
    if (!token) {
      console.error('❌ NO TOKEN FOUND!');
      this.toastr.error('Authentication token missing. Please login again.', 'Error');
      return;
    }

    if (userStr) {
      const user = JSON.parse(userStr);
      console.log('  - User role:', user.role);
      console.log('  - User name:', user.name);
      console.log('  - User email:', user.email);
      
      if (user.role !== 'Admin') {
        console.error('❌ AUTHORIZATION ERROR: User role is not Admin!');
        this.toastr.error(
          `You don't have permission to add employees. Your role: ${user.role}. Required: Admin`,
          'Authorization Error'
        );
        return;
      }
    }

    const formData = new FormData();
    formData.append('Name', this.newEmployee.name);
    formData.append('Email', this.newEmployee.email);
    
    // Add password (required for new, optional for edit)
    if (this.newEmployee.password && this.newEmployee.password.trim() !== '') {
      formData.append('Password', this.newEmployee.password);
      console.log('📝 Password included in request');
    } else if (!this.isEditMode) {
      this.toastr.error('Password is required for new employees', 'Validation Error');
      return;
    }
    
    formData.append('Salary', this.newEmployee.salary.toString());
    formData.append('DepartmentId', this.newEmployee.departmentId.toString());

    if (this.selectedProfileImage) {
      formData.append('profileImage', this.selectedProfileImage);
    }

    console.log('📤 Sending employee data to API...');
    console.log('📤 Request details:', {
      method: this.isEditMode ? 'PUT' : 'POST',
      url: this.isEditMode ? `/api/employee/${this.newEmployee.id}` : '/api/employee',
      hasToken: !!token,
      hasPassword: !!this.newEmployee.password
    });
    
    this.isLoading = true;

    const request = this.isEditMode
      ? this.employeeService.update(this.newEmployee.id, formData)
      : this.employeeService.create(formData);

    request.subscribe({
      next: () => {
        this.isLoading = false;
        console.log('✅ Employee saved successfully');
        const message = this.isEditMode 
          ? 'Employee updated successfully' 
          : 'Employee created successfully. They can now login with their email and password.';
        this.toastr.success(message, 'Success');
        this.loadEmployees();
        this.closeForm();
      },
      error: (err) => {
        this.isLoading = false;
        console.error('❌ Failed to save employee:', err);
        console.error('❌ Error details:', {
          status: err.status,
          statusText: err.statusText,
          message: err.message,
          error: err.error
        });
        
        if (err.status === 401) {
          this.toastr.error('Unauthorized. Your session may have expired. Please login again.', 'Authentication Error');
          console.error('🔐 401 Error - Token expired or invalid');
        } else if (err.status === 403) {
          this.toastr.error(
            'Forbidden. You don\'t have permission to perform this action. Only Admins can add employees.',
            'Authorization Error'
          );
          console.error('🚫 403 Error - User does not have Admin role');
          console.error('🚫 Check backend: Does the JWT token have the correct role claim?');
          console.error('🚫 Check backend: Is the [Authorize(Roles = "Admin")] attribute present?');
        } else {
          this.toastr.error('Operation failed: ' + (err.error?.message || err.message), 'Error');
        }
      }
    });
  }

  deleteEmployee(id: number): void {
    if (confirm('Are you sure you want to delete this employee?')) {
      this.employeeService.delete(id).subscribe({
        next: () => {
          this.toastr.success('Employee deleted successfully', 'Success');
          this.loadEmployees();
        },
        error: (err) => {
          this.toastr.error('Failed to delete employee', 'Error');
          console.error(err);
        }
      });
    }
  }

}
