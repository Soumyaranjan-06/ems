import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { WorkingStatusService } from '../../services/working-status.service';
import { CheckInOut } from '../../models/checkinout.model';
import { ToastrService } from 'ngx-toastr';

interface DailyAttendanceSummary {
  employeeId: number;
  employeeName: string;
  departmentName: string;
  designation: string;
  profileImageUrl: string | null;
  sessions: CheckInOut[];
  totalHours: number;
  currentStatus: 'Checked In' | 'Checked Out' | 'Not Checked In' | 'On Leave' | 'In Office' | 'Work From Home' | 'Absent';
  currentLocation: string | null;
  leaveReason?: string | null;
  workingStatusRemarks?: string | null;
  // Timing fields from WorkingStatus
  firstCheckInTime?: string | null;
  lastCheckOutTime?: string | null;
  checkInCount?: number;
  hasActiveCheckIn?: boolean;
}

@Component({
  selector: 'app-working-status',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './working-status.component.html',
  styleUrls: ['./working-status.component.css']
})
export class WorkingStatusComponent implements OnInit {
  attendanceSummaries: DailyAttendanceSummary[] = [];
  selectedDate: string = '';
  isLoading = false;

  constructor(
    private workingStatusService: WorkingStatusService,
    private toastr: ToastrService
  ) {}

  ngOnInit(): void {
    this.selectedDate = this.getTodayDate();
    this.loadWorkingStatus();
  }

  getTodayDate(): string {
    return new Date().toISOString().split('T')[0];
  }

  loadWorkingStatus(): void {
    this.isLoading = true;
    console.log('🔍 Loading working status for date:', this.selectedDate);
    
    // Backend now returns ALL employees with their status (including Absent and On Leave)
    // We no longer need to load employees separately and match them
    this.workingStatusService.getByDate(this.selectedDate).subscribe({
      next: (workingStatuses) => {
        console.log('📊 Received working statuses from API:', workingStatuses);
        console.log('📊 Total employees returned:', workingStatuses?.length || 0);
        
        if (!workingStatuses || !Array.isArray(workingStatuses)) {
          console.warn('⚠️ No working statuses received or invalid format');
          this.attendanceSummaries = [];
          this.isLoading = false;
          return;
        }
        
        // Backend returns complete data for each employee
        // Map to our summary format
        this.attendanceSummaries = workingStatuses.map(ws => {
          const summary: DailyAttendanceSummary = {
            employeeId: ws.employeeId,
            employeeName: ws.employeeName,
            departmentName: ws.departmentName,
            designation: ws.designation,
            profileImageUrl: ws.profileImageUrl,
            sessions: [], // Sessions are embedded in timing fields
            totalHours: ws.totalHours || 0,
            currentStatus: ws.status as any,
            currentLocation: ws.status === 'In Office' ? 'In Office' : 
                           ws.status === 'Work From Home' ? 'Work From Home' : null,
            leaveReason: ws.status === 'On Leave' ? ws.remarks : undefined,
            workingStatusRemarks: ws.status !== 'On Leave' ? ws.remarks : undefined,
            firstCheckInTime: ws.firstCheckInTime,
            lastCheckOutTime: ws.lastCheckOutTime,
            checkInCount: ws.checkInCount || 0,
            hasActiveCheckIn: ws.hasActiveCheckIn || false
          };
          
          console.log(`Employee ${ws.employeeName}:`, {
            status: ws.status,
            hasActiveCheckIn: ws.hasActiveCheckIn,
            totalHours: ws.totalHours,
            firstCheckIn: ws.firstCheckInTime,
            lastCheckOut: ws.lastCheckOutTime,
            checkInCount: ws.checkInCount,
            remarks: ws.remarks
          });
          
          return summary;
        });
        
        console.log('✅ Final attendance summaries:', this.attendanceSummaries.length, 'employees');
        
        // Log status breakdown
        const statusCounts = this.attendanceSummaries.reduce((acc, s) => {
          acc[s.currentStatus] = (acc[s.currentStatus] || 0) + 1;
          return acc;
        }, {} as Record<string, number>);
        console.log('📊 Status breakdown:', statusCounts);
        
        this.isLoading = false;
      },
      error: (err) => {
        console.error('❌ Failed to load working status:', err);
        console.error('Error details:', {
          status: err.status,
          statusText: err.statusText,
          message: err.message,
          error: err.error
        });
        
        if (err.status === 403) {
          this.toastr.error('You do not have permission to view team status', 'Access Denied');
        } else {
          this.toastr.error('Failed to load working status', 'Error');
        }
        
        this.attendanceSummaries = [];
        this.isLoading = false;
      }
    });
  }

  onDateChange(): void {
    this.loadWorkingStatus();
  }

  getStatusIcon(status: string): string {
    switch (status) {
      case 'Checked In': return '✅';
      case 'Checked Out': return '🚪';
      case 'In Office': return '🏢';
      case 'Work From Home': return '🏠';
      case 'On Leave': return '🏖️';
      case 'Absent': return '❌';
      case 'Not Checked In': return '❌';
      default: return '❓';
    }
  }

  getStatusClass(status: string): string {
    switch (status) {
      case 'Checked In': return 'status-checked-in';
      case 'In Office': return 'status-checked-in';
      case 'Checked Out': return 'status-checked-out';
      case 'Work From Home': return 'status-work-from-home';
      case 'On Leave': return 'status-on-leave';
      case 'Absent': return 'status-absent';
      case 'Not Checked In': return 'status-not-checked-in';
      default: return 'status-unknown';
    }
  }

  getLocationIcon(location: string | null): string {
    switch (location) {
      case 'In Office': return '🏢';
      case 'Work From Home': return '🏠';
      default: return '-';
    }
  }

  getTotalHoursDisplay(hours: number | null): string {
    if (!hours) return '0h 0m';
    const h = Math.floor(hours);
    const m = Math.round((hours - h) * 60);
    return `${h}h ${m}m`;
  }
}
