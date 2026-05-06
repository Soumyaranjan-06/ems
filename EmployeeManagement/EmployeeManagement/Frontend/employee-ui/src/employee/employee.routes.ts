import { Routes } from '@angular/router';

export const EMPLOYEE_ROUTES: Routes = [
  { path: '', redirectTo: 'dashboard', pathMatch: 'full' },
  {
    path: 'dashboard',
    loadComponent: () => import('./dashboard/employee-dashboard.component').then(m => m.EmployeeDashboardComponent)
  },
  {
    path: 'check-in-out',
    loadComponent: () => import('./check-in-out/check-in-out.component').then(m => m.CheckInOutComponent)
  },
  {
    path: 'worksphere',
    loadComponent: () => import('./worksphere/employee-worksphere.component').then(m => m.EmployeeWorkSphereComponent)
  },
  {
    path: 'apply-leave',
    loadComponent: () => import('./apply-leave/apply-leave.component').then(m => m.ApplyLeaveComponent)
  },
  {
    path: 'project-pulse',
    loadComponent: () => import('./project-pulse/project-pulse.component').then(m => m.ProjectPulseComponent)
  }
];
