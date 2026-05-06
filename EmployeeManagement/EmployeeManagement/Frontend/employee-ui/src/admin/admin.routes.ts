import { Routes } from '@angular/router';
import { AdminDashboardComponent } from './dashboard/admin-dashboard.component';
import { EmployeeManagementComponent } from './employee-management/employee-management.component';
import { WorkingStatusComponent } from './working-status/working-status.component';

export const ADMIN_ROUTES: Routes = [
  {
    path: '',
    component: AdminDashboardComponent,
    children: [
      { path: '', redirectTo: 'employees', pathMatch: 'full' },
      { path: 'employees', component: EmployeeManagementComponent },
      { path: 'working-status', component: WorkingStatusComponent },
      { 
        path: 'projects', 
        loadComponent: () => import('./project-management/project-management.component').then(m => m.ProjectManagementComponent)
      },
      { 
        path: 'project-admins', 
        loadComponent: () => import('./project-admin-management/project-admin-management.component').then(m => m.ProjectAdminManagementComponent)
      },
      { 
        path: 'project-hierarchy', 
        loadComponent: () => import('./project-hierarchy/project-hierarchy.component').then(m => m.ProjectHierarchyComponent)
      }
    ]
  }
];
