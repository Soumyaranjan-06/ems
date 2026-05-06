import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { EmployeeService  } from '../services/employee';
import { AuthService } from '../services/auth';
import { ToastrService } from 'ngx-toastr';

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

@Component({
  selector: 'app-employee',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './employee.html',
  styleUrl: './employee.css',
})
export class EmployeeComponent implements OnInit {

  employees: EmployeeInfo[] = [];

  newEmployee: EmployeeInfo = {
    name: '',
    email: '',
    passwordHash: '',
    salary: 0,
    departmentId: 0,
    profileImage: '',
    documents: []
  };

  // File upload properties
  selectedProfileImage: File | null = null;
  selectedDocuments: File[] = [];
  profileImagePreview: string | null = null;

  // Validation properties
  formErrors = {
    name: '',
    email: '',
    passwordHash: '',
    salary: '',
    departmentId: '',
    profileImage: '',
    documents: ''
  };

  formTouched = {
    name: false,
    email: false,
    passwordHash: false,
    salary: false,
    departmentId: false,
    profileImage: false,
    documents: false
  };

  showPasswordHash = false;

  isLoggingOut = false;
  currentUser: any = null;
  isAuthenticated = false;

  constructor(
    private employeeService: EmployeeService,
    private authService: AuthService,
    private router: Router,
    private toastr: ToastrService
  ) {}

  logout(): void {
    this.isLoggingOut = true;
    this.authService.logout().subscribe({
      next: (response) => {
        this.isLoggingOut = false;
        this.toastr.success('Logged out successfully', 'Success');
        this.isAuthenticated = false;
        this.currentUser = null;
        this.router.navigate(['/employee']);
      },
      error: (error) => {
        this.isLoggingOut = false;
        // Even if logout API fails, clear local auth and redirect
        this.authService.clearAuth();
        this.toastr.info('Logged out', 'Info');
        this.isAuthenticated = false;
        this.currentUser = null;
        this.router.navigate(['/employee']);
      }
    });
  }

  navigateToLogin(): void {
    this.router.navigate(['/login']);
  }

  ngOnInit(): void {
    this.currentUser = this.authService.getUser();
    this.isAuthenticated = this.authService.isAuthenticated();
    this.loadEmployees();
  }

  // Validate individual field
  validateField(fieldName: keyof typeof this.formErrors): void {
    this.formTouched[fieldName] = true;
    
    switch (fieldName) {
      case 'name':
        if (!this.newEmployee.name || this.newEmployee.name.trim() === '') {
          this.formErrors.name = 'Name is required';
        } else if (this.newEmployee.name.trim().length < 2) {
          this.formErrors.name = 'Name must be at least 2 characters';
        } else if (this.newEmployee.name.trim().length > 100) {
          this.formErrors.name = 'Name must not exceed 100 characters';
        } else {
          this.formErrors.name = '';
        }
        break;

      case 'email':
        if (!this.newEmployee.email || this.newEmployee.email.trim() === '') {
          this.formErrors.email = 'Email is required';
        } else {
          const emailPattern = /^[a-zA-Z0-9._-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$/;
          if (!emailPattern.test(this.newEmployee.email)) {
            this.formErrors.email = 'Please enter a valid email address';
          } else {
            this.formErrors.email = '';
          }
        }
        break;

      case 'passwordHash':
        // Only validate passwordHash for new employees (not editing)
        if (!this.newEmployee.id) {
          if (!this.newEmployee.passwordHash || this.newEmployee.passwordHash.trim() === '') {
            this.formErrors.passwordHash = 'Password is required';
          } else if (this.newEmployee.passwordHash.length < 6) {
            this.formErrors.passwordHash = 'Password must be at least 6 characters';
          } else if (this.newEmployee.passwordHash.length > 50) {
            this.formErrors.passwordHash = 'Password must not exceed 50 characters';
          } else {
            this.formErrors.passwordHash = '';
          }
        } else {
          // For editing, passwordHash is optional
          if (this.newEmployee.passwordHash && this.newEmployee.passwordHash.trim() !== '') {
            if (this.newEmployee.passwordHash.length < 6) {
              this.formErrors.passwordHash = 'Password must be at least 6 characters';
            } else if (this.newEmployee.passwordHash.length > 50) {
              this.formErrors.passwordHash = 'Password must not exceed 50 characters';
            } else {
              this.formErrors.passwordHash = '';
            }
          } else {
            this.formErrors.passwordHash = '';
          }
        }
        break;

      case 'salary':
        if (!this.newEmployee.salary || this.newEmployee.salary === 0) {
          this.formErrors.salary = 'Salary is required';
        } else if (this.newEmployee.salary < 0) {
          this.formErrors.salary = 'Salary must be a positive number';
        } else if (this.newEmployee.salary > 10000000) {
          this.formErrors.salary = 'Salary seems unrealistic';
        } else {
          this.formErrors.salary = '';
        }
        break;

      case 'departmentId':
        if (!this.newEmployee.departmentId || this.newEmployee.departmentId === 0) {
          this.formErrors.departmentId = 'Department is required';
        } else {
          this.formErrors.departmentId = '';
        }
        break;

      case 'profileImage':
        if (!this.selectedProfileImage && !this.newEmployee.profileImage) {
          this.formErrors.profileImage = 'Profile image is required';
        } else {
          this.formErrors.profileImage = '';
        }
        break;

      case 'documents':
        if (this.selectedDocuments.length === 0 && (!this.newEmployee.documents || this.newEmployee.documents.length === 0)) {
          this.formErrors.documents = 'At least one document is required';
        } else {
          this.formErrors.documents = '';
        }
        break;
    }
  }

  // Validate all fields
  validateForm(): boolean {
    // Mark all fields as touched
    Object.keys(this.formTouched).forEach(key => {
      this.formTouched[key as keyof typeof this.formTouched] = true;
    });

    // Validate all fields
    this.validateField('name');
    this.validateField('email');
    this.validateField('passwordHash');
    this.validateField('salary');
    this.validateField('departmentId');
    this.validateField('profileImage');
    this.validateField('documents');

    // Check if there are any errors
    const hasErrors = Object.values(this.formErrors).some(error => error !== '');
    
    return !hasErrors;
  }

  loadEmployees(): void {
    console.log('🔄 Loading employees from API...');
    this.employeeService.getEmployees()
      .subscribe({
        next: (data: EmployeeInfo[]) => {
          console.log('✅ Employees loaded:', data);
          console.log('📊 Sample employee data:', data[0]);
          if (data.length > 0) {
            console.log('🖼️ First employee profileImage:', data[0].profileImage);
          }
          this.employees = data;
        },
        error: (err: any) => {
          console.error('❌ Error fetching employees:', err);
        }
      });
  }

  addEmployee(): void {
    this.employeeService.createEmployee(this.newEmployee, this.selectedProfileImage, this.selectedDocuments)
      .subscribe({
        next: () => {
          this.loadEmployees();
          this.resetForm();
        },
        error: (err: any) => {
          console.log('Error adding employee', err);
        }
      });
  }

deleteEmployee(id: number): void {
  this.employeeService.deleteEmployee(id)
    .subscribe({
      next: () => {
        this.toastr.warning('Employee deleted 🗑️');
        this.loadEmployees();
      },
      error: () => {
        this.toastr.error('Delete failed ❌');
      }
    });
}

  

resetForm(): void {
  this.newEmployee = {
    id: undefined,
    name: '',
    email: '',
    passwordHash: '',
    salary: 0,
    departmentId: 0,
    profileImage: '',
    documents: []
  };
  this.selectedProfileImage = null;
  this.selectedDocuments = [];
  this.profileImagePreview = null;
  this.showPasswordHash = false;
  
  // Reset validation
  this.formErrors = {
    name: '',
    email: '',
    passwordHash: '',
    salary: '',
    departmentId: '',
    profileImage: '',
    documents: ''
  };
  
  this.formTouched = {
    name: false,
    email: false,
    passwordHash: false,
    salary: false,
    departmentId: false,
    profileImage: false,
    documents: false
  };
}

editEmployee(emp: EmployeeInfo): void {
  this.newEmployee = { ...emp };
  // Don't populate passwordHash when editing for security
  this.newEmployee.passwordHash = '';
  this.profileImagePreview = emp.profileImage || null;
  this.selectedProfileImage = null;
  this.selectedDocuments = [];
  this.showPasswordHash = false;
}

togglePasswordHashVisibility(): void {
  this.showPasswordHash = !this.showPasswordHash;
}

// Handle profile image selection
onProfileImageSelect(event: any): void {
  const file = event.target.files[0];
  if (file) {
    // Validate file type
    const validImageTypes = ['image/jpeg', 'image/jpg', 'image/png', 'image/gif', 'image/webp'];
    if (!validImageTypes.includes(file.type)) {
      this.toastr.error('Please select a valid image file (JPEG, PNG, GIF, WEBP)');
      return;
    }

    // Validate file size (max 5MB)
    if (file.size > 5 * 1024 * 1024) {
      this.toastr.error('Image size should not exceed 5MB');
      return;
    }

    this.selectedProfileImage = file;

    // Create preview
    const reader = new FileReader();
    reader.onload = (e: any) => {
      this.profileImagePreview = e.target.result;
    };
    reader.readAsDataURL(file);
    
    // Validate field after selection
    this.validateField('profileImage');
  }
}

// Handle document selection
onDocumentsSelect(event: any): void {
  const files = Array.from(event.target.files) as File[];
  
  if (files.length > 0) {
    // Validate file types
    const validDocTypes = [
      'application/pdf',
      'application/msword',
      'application/vnd.openxmlformats-officedocument.wordprocessingml.document',
      'application/vnd.ms-excel',
      'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet',
      'image/jpeg',
      'image/jpg',
      'image/png'
    ];

    for (const file of files) {
      if (!validDocTypes.includes(file.type)) {
        this.toastr.error(`Invalid file type: ${file.name}. Allowed: PDF, DOC, DOCX, XLS, XLSX, Images`);
        return;
      }

      // Validate file size (max 10MB per file)
      if (file.size > 10 * 1024 * 1024) {
        this.toastr.error(`File ${file.name} exceeds 10MB limit`);
        return;
      }
    }

    this.selectedDocuments = [...this.selectedDocuments, ...files];
    this.toastr.info(`${files.length} document(s) selected`);
    
    // Validate field after selection
    this.validateField('documents');
  }
}

// Remove selected document
removeDocument(index: number): void {
  this.selectedDocuments.splice(index, 1);
  this.toastr.info('Document removed');
  this.validateField('documents');
}

// Remove profile image
removeProfileImage(): void {
  this.selectedProfileImage = null;
  this.profileImagePreview = null;
  this.newEmployee.profileImage = '';
  this.toastr.info('Profile image removed');
  this.validateField('profileImage');
}

openInNewTab(url: string): void {
  window.open(url, '_blank');
}

// Handle image load errors
onImageError(event: any): void {
  event.target.src = 'data:image/svg+xml;base64,PHN2ZyB3aWR0aD0iNzUiIGhlaWdodD0iNzUiIHZpZXdCb3g9IjAgMCA3NSA3NSIgZmlsbD0ibm9uZSIgeG1sbnM9Imh0dHA6Ly93d3cudzMub3JnLzIwMDAvc3ZnIj4KICA8cmVjdCB3aWR0aD0iNzUiIGhlaWdodD0iNzUiIGZpbGw9IiNlMGUwZTAiLz4KICA8dGV4dCB4PSI1MCUiIHk9IjUwJSIgZm9udC1mYW1pbHk9IkFyaWFsIiBmb250LXNpemU9IjE0IiBmaWxsPSIjOTk5IiB0ZXh0LWFuY2hvcj0ibWlkZGxlIiBkeT0iLjNlbSI+Tm8gSW1hZ2U8L3RleHQ+Cjwvc3ZnPg==';
  event.target.style.cursor = 'default';
}

// Get document icon based on file extension
getDocumentIcon(url: string): string {
  const extension = url.split('.').pop()?.toLowerCase();
  switch (extension) {
    case 'pdf':
      return 'fa-file-pdf-o';
    case 'doc':
    case 'docx':
      return 'fa-file-word-o';
    case 'xls':
    case 'xlsx':
      return 'fa-file-excel-o';
    case 'jpg':
    case 'jpeg':
    case 'png':
    case 'gif':
      return 'fa-file-image-o';
    default:
      return 'fa-file-text-o';
  }
}

// Get document name from URL
getDocumentName(url: string): string {
  const parts = url.split('/');
  const filename = parts[parts.length - 1];
  // Decode URL encoding and limit length
  const decoded = decodeURIComponent(filename);
  return decoded.length > 20 ? decoded.substring(0, 17) + '...' : decoded;
}

async saveEmployee(): Promise<void> {
  if (!this.validateForm()) {
    this.toastr.error('Please fill all required fields correctly');
    return;
  }

  if (this.newEmployee.id) {
    this.employeeService.updateEmployee(
      this.newEmployee.id,
      this.newEmployee,
      this.selectedProfileImage,
      this.selectedDocuments
    ).subscribe({
      next: () => {
        this.toastr.success('Employee updated successfully ✏️');
        this.loadEmployees();
        this.resetForm();
      },
      error: () => {
        this.toastr.error('Update failed ❌');
      }
    });

  } 
  else {
    this.employeeService.createEmployee(
      this.newEmployee,
      this.selectedProfileImage,
      this.selectedDocuments
    ).subscribe({
      next: () => {
        this.toastr.success('Employee added successfully ✅');
        this.loadEmployees();
        this.resetForm();
      },
      error: () => {
        this.toastr.error('Add failed ❌');
      }
    });
  }
}
}
