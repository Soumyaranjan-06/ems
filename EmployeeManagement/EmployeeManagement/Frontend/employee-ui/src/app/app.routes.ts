import { Routes } from '@angular/router';
import { LoginComponent } from '../login/login';
import { AuthGuard } from '../guards/auth.guard';
import { AdminGuard } from '../guards/admin.guard';
import { ProjectAdminGuard } from '../guards/project-admin.guard';
import { EmployeeGuard } from '../guards/employee.guard';

export const routes: Routes = [
  { path: '', redirectTo: '/login', pathMatch: 'full' },
  { path: 'login', component: LoginComponent },
  
  // Admin Routes
  { 
    path: 'admin', 
    canActivate: [AuthGuard, AdminGuard],
    loadChildren: () => import('../admin/admin.routes').then(m => m.ADMIN_ROUTES)
  },
  
  // Project Admin Routes
  { 
    path: 'project-admin', 
    canActivate: [AuthGuard, ProjectAdminGuard],
    loadChildren: () => import('../project-admin/project-admin.routes').then(m => m.PROJECT_ADMIN_ROUTES)
  },
  
  // Employee Routes
  { 
    path: 'employee', 
    canActivate: [AuthGuard, EmployeeGuard],
    loadChildren: () => import('../employee/employee.routes').then(m => m.EMPLOYEE_ROUTES)
  },
  
  { path: '**', redirectTo: '/login' }
];
