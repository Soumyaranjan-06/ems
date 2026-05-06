import { Routes } from '@angular/router';

export const PROJECT_ADMIN_ROUTES: Routes = [
  { path: '', redirectTo: 'dashboard', pathMatch: 'full' },
  {
    path: 'dashboard',
    loadComponent: () => import('./dashboard/project-admin-dashboard.component').then(m => m.ProjectAdminDashboardComponent)
  },
  {
    path: 'talent-nexus',
    loadComponent: () => import('./talent-nexus/talent-nexus.component').then(m => m.TalentNexusComponent)
  },
  {
    path: 'project-requests',
    loadComponent: () => import('./project-requests/project-requests.component').then(m => m.ProjectRequestsComponent)
  },
  {
    path: 'worksphere',
    loadComponent: () => import('./worksphere/project-admin-worksphere.component').then(m => m.ProjectAdminWorkSphereComponent)
  },
  {
    path: 'projects',
    loadComponent: () => import('./project-overview/project-overview.component').then(m => m.ProjectOverviewComponent)
  }
];
