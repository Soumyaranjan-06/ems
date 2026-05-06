/**
 * Check-In/Check-Out Models
 * For attendance tracking system with multiple check-ins per day
 */

export interface CheckInOut {
  id: number;
  employeeId: number;
  employeeName: string;
  date: string;
  checkInTime: string | null;
  checkOutTime: string | null;
  workLocation: 'In Office' | 'Work From Home' | null;
  totalHours: number | null;
  status: 'Checked In' | 'Checked Out';
}

// For displaying daily summary with multiple sessions
export interface DailyAttendance {
  employeeId: number;
  employeeName: string;
  date: string;
  sessions: CheckInOut[]; // Multiple check-in/out sessions
  totalHours: number; // Cumulative hours for the day
  currentStatus: 'Checked In' | 'Checked Out';
  currentLocation: 'In Office' | 'Work From Home' | null;
}

export interface CheckInRequest {
  workLocation: 'In Office' | 'Work From Home';
}

export interface CheckOutRequest {
  // Empty - no body needed
}
