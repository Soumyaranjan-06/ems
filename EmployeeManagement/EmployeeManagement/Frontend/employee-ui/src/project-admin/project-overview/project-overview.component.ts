import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-project-overview',
  standalone: true,
  imports: [CommonModule],
  template: '<div class="container"><h1><i class="fa fa-folder-open"></i> Project Overview</h1><p>View all projects - Coming soon</p></div>',
  styles: ['.container { padding: 2rem; background: #f5f7fa; min-height: 100vh; } h1 { color: #2C5F7C; display: flex; align-items: center; gap: 10px; }']
})
export class ProjectOverviewComponent {}
