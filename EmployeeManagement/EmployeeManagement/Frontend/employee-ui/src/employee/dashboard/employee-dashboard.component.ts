import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { AuthService } from '../../services/auth';

@Component({
  selector: 'app-employee-dashboard',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="dashboard-container">
      <div class="header">
        <h1><i class="fa fa-user"></i> Employee Dashboard</h1>
        <button class="logout-btn" (click)="logout()">
          <i class="fa fa-sign-out"></i> Logout
        </button>
      </div>
      <div class="content">
        <div class="welcome-card">
          <h2>Welcome, {{userName}}!</h2>
          <p>Employee Dashboard</p>
        </div>
        <div class="menu-grid">
          <div class="menu-card" (click)="navigate('/employee/check-in-out')">
            <i class="fa fa-clock-o"></i>
            <h3>Check-In/Out</h3>
          </div>
          <div class="menu-card" (click)="navigate('/employee/worksphere')">
            <i class="fa fa-bar-chart"></i>
            <h3>WorkSphere</h3>
          </div>
          <div class="menu-card" (click)="navigate('/employee/apply-leave')">
            <i class="fa fa-calendar"></i>
            <h3>Apply Leave</h3>
          </div>
          <div class="menu-card" (click)="navigate('/employee/project-pulse')">
            <i class="fa fa-folder"></i>
            <h3>Project Pulse</h3>
          </div>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .dashboard-container { padding: 2rem; background: #f5f7fa; min-height: 100vh; }
    .header { display: flex; justify-content: space-between; align-items: center; background: white; padding: 1.5rem; border-radius: 12px; margin-bottom: 1.5rem; box-shadow: 0 4px 12px rgba(44, 95, 124, 0.1); }
    .header h1 { margin: 0; color: #2C5F7C; display: flex; align-items: center; gap: 10px; }
    .logout-btn { background: linear-gradient(135deg, #eb3349 0%, #f45c43 100%); color: white; border: none; padding: 10px 20px; border-radius: 25px; cursor: pointer; font-weight: 600; display: flex; align-items: center; gap: 8px; }
    .content { background: white; padding: 2rem; border-radius: 12px; box-shadow: 0 4px 12px rgba(44, 95, 124, 0.1); }
    .welcome-card { text-align: center; padding: 2rem; margin-bottom: 2rem; background: linear-gradient(135deg, rgba(135, 206, 235, 0.1) 0%, rgba(74, 144, 184, 0.05) 100%); border-radius: 12px; }
    .menu-grid { display: grid; grid-template-columns: repeat(auto-fit, minmax(250px, 1fr)); gap: 1.5rem; }
    .menu-card { background: linear-gradient(135deg, rgba(135, 206, 235, 0.1) 0%, rgba(74, 144, 184, 0.05) 100%); padding: 2rem; border-radius: 12px; text-align: center; cursor: pointer; transition: all 0.3s; border: 2px solid rgba(135, 206, 235, 0.3); }
    .menu-card:hover { transform: translateY(-5px); box-shadow: 0 12px 30px rgba(44, 95, 124, 0.2); }
    .menu-card i { font-size: 3rem; color: #4A90B8; margin-bottom: 1rem; }
    .menu-card h3 { color: #2C5F7C; margin: 0; }
  `]
})
export class EmployeeDashboardComponent implements OnInit {
  userName: string = '';
  
  constructor(
    private router: Router,
    private authService: AuthService
  ) {}
  
  ngOnInit(): void {
    const user = this.authService.getUser();
    this.userName = user?.name || 'Employee';
  }
  
  navigate(path: string): void {
    this.router.navigate([path]);
  }
  
  logout(): void {
    this.authService.logout().subscribe({
      next: () => this.router.navigate(['/login']),
      error: () => {
        this.authService.clearAuth();
        this.router.navigate(['/login']);
      }
    });
  }
}
