import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-project-hierarchy',
  standalone: true,
  imports: [CommonModule],
  template: '<div class="container"><h1><i class="fa fa-sitemap"></i> Project Hierarchy</h1><p>View project hierarchy - Coming soon</p></div>',
  styles: ['.container { padding: 2rem; background: #f5f7fa; min-height: 100vh; } h1 { color: #2C5F7C; display: flex; align-items: center; gap: 10px; }']
})
export class ProjectHierarchyComponent {}
