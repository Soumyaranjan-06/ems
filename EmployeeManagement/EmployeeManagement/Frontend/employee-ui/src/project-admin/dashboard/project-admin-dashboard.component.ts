import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { AuthService } from '../../services/auth';

@Component({
  selector: 'app-project-admin-dashboard',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="dashboard-container">
      <div class="header">
        <h1><i class="fa fa-tachometer"></i> Project Admin Dashboard</h1>
        <button class="logout-btn" (click)="logout()">
          <i class="fa fa-sign-out"></i> Logout
        </button>
      </div>
      <div class="content">
        <div class="welcome-card">
          <h2>Welcome, {{userName}}!</h2>
          <p>Project Admin Dashboard - Manage projects and employee assignments</p>
        </div>
        <div class="menu-grid">
          <div class="menu-card" (click)="navigate('/project-admin/talent-nexus')">
            <i class="fa fa-users"></i>
            <h3>Talent Nexus</h3>
            <p>Assign employees to projects</p>
          </div>
          <div class="menu-card" (click)="navigate('/project-admin/project-requests')">
            <i class="fa fa-inbox"></i>
            <h3>Project Requests</h3>
            <p>Approve/reject employee requests</p>
          </div>
          <div class="menu-card" (click)="navigate('/project-admin/worksphere')">
            <i class="fa fa-bar-chart"></i>
            <h3>WorkSphere</h3>
            <p>View employee working status</p>
          </div>
          <div class="menu-card" (click)="navigate('/project-admin/projects')">
            <i class="fa fa-folder-open"></i>
            <h3>Projects</h3>
            <p>View all projects</p>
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
    .logout-btn:hover { transform: translateY(-2px); box-shadow: 0 6px 20px rgba(235, 51, 73, 0.4); }
    .content { background: white; padding: 2rem; border-radius: 12px; box-shadow: 0 4px 12px rgba(44, 95, 124, 0.1); }
    .welcome-card { text-align: center; padding: 2rem; margin-bottom: 2rem; background: linear-gradient(135deg, rgba(135, 206, 235, 0.1) 0%, rgba(74, 144, 184, 0.05) 100%); border-radius: 12px; }
    .welcome-card h2 { color: #2C5F7C; margin: 0 0 0.5rem 0; }
    .welcome-card p { color: #666; margin: 0; }
    .menu-grid { display: grid; grid-template-columns: repeat(auto-fit, minmax(250px, 1fr)); gap: 1.5rem; }
    .menu-card { background: linear-gradient(135deg, rgba(135, 206, 235, 0.1) 0%, rgba(74, 144, 184, 0.05) 100%); padding: 2rem; border-radius: 12px; text-align: center; cursor: pointer; transition: all 0.3s; border: 2px solid rgba(135, 206, 235, 0.3); }
    .menu-card:hover { transform: translateY(-5px); box-shadow: 0 12px 30px rgba(44, 95, 124, 0.2); border-color: #4A90B8; }
    .menu-card i { font-size: 3rem; color: #4A90B8; margin-bottom: 1rem; }
    .menu-card h3 { color: #2C5F7C; margin: 0 0 0.5rem 0; }
    .menu-card p { color: #666; margin: 0; font-size: 0.9rem; }
  `]
})
export class ProjectAdminDashboardComponent implements OnInit {
  userName: string = '';

  constructor(
    private router: Router,
    private authService: AuthService
  ) {}

  ngOnInit(): void {
    const user = this.authService.getUser();
    this.userName = user?.name || 'Project Admin';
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
