export interface WorkingStatus {
  id: number;
  employeeId: number;
  employeeName: string;
  status: 'In Office' | 'Work From Home' | 'On Leave' | 'Absent' | 'Checked Out';
  date: string;
  remarks: string | null;
  profileImageUrl: string | null;
  designation: string;
  departmentName: string;
  // Timing fields added from backend
  firstCheckInTime: string | null;
  lastCheckOutTime: string | null;
  totalHours: number;
  checkInCount: number;
  hasActiveCheckIn: boolean;
}

export interface CreateStatusRequest {
  employeeId: number;
  status: 'In Office' | 'Work From Home' | 'On Leave' | 'Absent' | 'Checked Out';
  date: string;
  remarks?: string;
}

export interface UpdateStatusRequest {
  status: 'In Office' | 'Work From Home' | 'On Leave' | 'Absent' | 'Checked Out';
  date: string;
  remarks?: string;
}
