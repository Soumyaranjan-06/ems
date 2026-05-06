import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterModule } from '@angular/router';
import { AuthService } from '../../services/auth';
import { User } from '../../models/auth.model';
import { ToastrService } from 'ngx-toastr';

@Component({
  selector: 'app-admin-dashboard',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './admin-dashboard.component.html',
  styleUrls: ['./admin-dashboard.component.css']
})
export class AdminDashboardComponent implements OnInit {
  currentUser: User | null = null;
  isSideMenuOpen = true;
  isLoggingOut = false;

  menuItems = [
    { path: 'employees', icon: '👥', label: 'Employee Management', active: true },
    { path: 'working-status', icon: '📊', label: 'Working Status', active: false },
    { path: 'projects', icon: '📁', label: 'Project Management', active: false },
    { path: 'project-admins', icon: '👨‍💼', label: 'Project Admin Management', active: false },
    { path: 'project-hierarchy', icon: '🌳', label: 'Project Hierarchy', active: false }
  ];

  constructor(
    private authService: AuthService,
    private router: Router,
    private toastr: ToastrService
  ) {}

  ngOnInit(): void {
    this.currentUser = this.authService.getUser();
  }

  toggleSideMenu(): void {
    this.isSideMenuOpen = !this.isSideMenuOpen;
  }

  setActiveMenu(path: string): void {
    this.menuItems.forEach(item => {
      item.active = item.path === path;
    });
  }

  logout(): void {
    this.isLoggingOut = true;
    this.authService.logout().subscribe({
      next: () => {
        this.isLoggingOut = false;
        this.toastr.success('Logged out successfully', 'Success');
        this.router.navigate(['/login']);
      },
      error: () => {
        this.isLoggingOut = false;
        this.authService.clearAuth();
        this.toastr.info('Logged out', 'Info');
        this.router.navigate(['/login']);
      }
    });
  }
}
