import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, ActivatedRoute } from '@angular/router';
import { AuthService } from '../services/auth';
import { LoginRequest } from '../models/auth.model';
import { ToastrService } from 'ngx-toastr';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './login.html',
  styleUrls: ['./login.css']
})
export class LoginComponent implements OnInit {
  loginData: LoginRequest = {
    email: '',
    password: ''
  };

  isLoading = false;
  showPassword = false;
  returnUrl: string = '';

  constructor(
    private authService: AuthService,
    private router: Router,
    private route: ActivatedRoute,
    private toastr: ToastrService
  ) {}

  ngOnInit(): void {
    // Get return URL from route parameters or default to role-based redirect
    this.returnUrl = this.route.snapshot.queryParams['returnUrl'] || '';
    
    // Redirect if already logged in
    if (this.authService.isAuthenticated()) {
      console.log('🔐 Unified Auth - Already authenticated, redirecting...');
      this.redirectBasedOnRole();
    }
  }

  onSubmit(): void {
    // Validation
    if (!this.loginData.email || !this.loginData.password) {
      this.toastr.error('Please enter both email and password', 'Validation Error');
      return;
    }

    // Email validation
    const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
    if (!emailRegex.test(this.loginData.email)) {
      this.toastr.error('Please enter a valid email address', 'Validation Error');
      return;
    }

    // Password validation
    if (this.loginData.password.length < 6) {
      this.toastr.error('Password must be at least 6 characters', 'Validation Error');
      return;
    }

    console.log('🚀 Unified Auth - Submitting login with:', {
      email: this.loginData.email,
      password: '***' // Don't log actual password
    });

    this.isLoading = true;

    // Use unified auth service login
    this.authService.login(this.loginData).subscribe({
      next: (response) => {
        console.log('📥 Unified Auth - Login response received:', response);
        this.isLoading = false;
        
        if (response.status === 'success') {
          const user = this.authService.getUser();
          this.toastr.success(
            `Welcome back, ${user?.name || 'User'}!`, 
            'Login Successful'
          );
          
          // Redirect based on role and designation
          this.redirectBasedOnRole();
        } else {
          this.toastr.error(response.message || 'Login failed', 'Error');
        }
      },
      error: (error) => {
        console.error('❌ Unified Auth - Login error:', {
          status: error.status,
          statusText: error.statusText,
          message: error.message,
          error: error.error,
          url: error.url
        });
        
        this.isLoading = false;
        
        // Handle different error scenarios
        if (error.status === 0) {
          this.toastr.error(
            'Cannot connect to authentication server. Please check if the backend is running.',
            'Connection Error',
            { timeOut: 5000 }
          );
        } else if (error.status === 401) {
          this.toastr.error(
            error.error?.message || 'Invalid email or password',
            'Authentication Failed'
          );
        } else if (error.status === 404) {
          this.toastr.error(
            'Authentication endpoint not found. Please contact support.',
            'Not Found'
          );
        } else if (error.status === 500) {
          this.toastr.error(
            'Server error occurred. Please try again later.',
            'Server Error'
          );
        } else {
          const errorMessage = error.error?.message || 'An unexpected error occurred';
          this.toastr.error(errorMessage, 'Login Failed');
        }
      }
    });
  }

  private redirectBasedOnRole(): void {
    const user = this.authService.getUser();
    const role = this.authService.getUserRole();
    
    console.log('🔀 Unified Auth - Redirecting user:', {
      role: role,
      name: user?.name
    });
    
    // 3-Role System Navigation
    switch (role) {
      case 'Admin':
        console.log('➡️ Redirecting to Admin Dashboard');
        this.router.navigate(['/admin']);
        break;
      case 'ProjectAdmin':
        console.log('➡️ Redirecting to Project Admin Dashboard');
        this.router.navigate(['/project-admin']);
        break;
      case 'Employee':
        console.log('➡️ Redirecting to Employee Dashboard');
        this.router.navigate(['/employee']);
        break;
      default:
        console.error('❌ Unknown role:', role);
        this.toastr.error('Invalid user role', 'Error');
        this.authService.clearAuth();
    }
  }

  togglePasswordVisibility(): void {
    this.showPassword = !this.showPassword;
  }
}
