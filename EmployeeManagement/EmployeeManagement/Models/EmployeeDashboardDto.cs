namespace EmployeeManagement.Models
{
    // ===== MODULE 1: Check-In / Check-Out DTOs =====
    
    public class CheckInDto
    {
        public string WorkLocation { get; set; } = "In Office"; // "In Office" or "Work From Home"
        public int? ProjectId { get; set; } // Optional: Check-in for specific project
    }

    public class CheckOutDto
    {
        public int CheckInId { get; set; }
    }

    public class CheckInOutStatusDto
    {
        public int? ActiveCheckInId { get; set; }
        public bool HasActiveCheckIn { get; set; }
        public DateTime? CheckInTime { get; set; }
        public string? WorkLocation { get; set; }
        public int? ProjectId { get; set; }
        public string? ProjectName { get; set; }
        public List<TodayCheckInOutDto> TodayCheckIns { get; set; } = new();
        public decimal TotalHoursToday { get; set; }
    }

    public class TodayCheckInOutDto
    {
        public int Id { get; set; }
        public DateTime CheckInTime { get; set; }
        public DateTime? CheckOutTime { get; set; }
        public string WorkLocation { get; set; } = string.Empty;
        public decimal? TotalHours { get; set; }
        public string? ProjectName { get; set; }
        public bool IsActive { get; set; } // CheckOutTime == null
    }

    // ===== MODULE 2: WorkSphere (Working Status) DTOs =====
    
    public class WorkSphereDto
    {
        public DateTime Date { get; set; }
        public string WorkMode { get; set; } = "Absent"; // "In Office", "Work From Home", "On Leave", "Absent"
        public DateTime? CheckInTime { get; set; }
        public DateTime? CheckOutTime { get; set; }
        public decimal TotalHours { get; set; }
        public bool HasActiveCheckIn { get; set; }
        
        // Project Mapping
        public bool IsAssignedToProject { get; set; }
        public List<EmployeeProjectDto> AssignedProjects { get; set; } = new();
        
        // Leave Status
        public bool OnLeave { get; set; }
        public string? LeaveReason { get; set; }
        public DateTime? LeaveFromDate { get; set; }
        public DateTime? LeaveToDate { get; set; }
    }

    public class EmployeeProjectDto
    {
        public int ProjectId { get; set; }
        public string ProjectName { get; set; } = string.Empty;
        public string ProjectDescription { get; set; } = string.Empty;
        public string ProjectAdminName { get; set; } = string.Empty;
        public DateTime AssignedDate { get; set; }
    }

    // ===== MODULE 3: Leave History DTOs =====
    
    public class LeaveHistoryDto
    {
        public int Id { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public string? LeaveType { get; set; }
        public string Reason { get; set; } = string.Empty;
        public string Status { get; set; } = "Approved"; // Always "Approved" (auto-approved)
        public DateTime AppliedAt { get; set; }
        public int TotalDays { get; set; }
    }

    // ===== MODULE 4: Project Pulse (Project Selection & Request) DTOs =====
    
    public class AvailableProjectDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ProjectAdminName { get; set; } = string.Empty;
        public string Status { get; set; } = "Active";
        public DateTime StartDate { get; set; }
        public int CurrentEmployeeCount { get; set; }
        public bool IsAlreadyAssigned { get; set; } // Employee is already in this project
        public bool HasPendingRequest { get; set; } // Employee has pending request for this project
    }

    public class SubmitProjectRequestDto
    {
        public List<int> ProjectIds { get; set; } = new(); // Can request multiple projects
        public string? RequestMessage { get; set; }
    }

    public class MyProjectRequestDto
    {
        public int Id { get; set; }
        public int ProjectId { get; set; }
        public string ProjectName { get; set; } = string.Empty;
        public string Status { get; set; } = "Pending"; // Pending, Approved, Rejected
        public string? RequestMessage { get; set; }
        public DateTime RequestedAt { get; set; }
        public DateTime? ReviewedAt { get; set; }
        public string? RejectionReason { get; set; }
        public string? ReviewedByName { get; set; } // Project Admin name
    }

    // ===== EMPLOYEE DASHBOARD SUMMARY DTO =====
    
    public class EmployeeDashboardSummaryDto
    {
        public EmployeeProfileDto Profile { get; set; } = new();
        public CheckInOutStatusDto CheckInStatus { get; set; } = new();
        public WorkSphereDto WorkSphere { get; set; } = new();
        public LeaveBalanceDto LeaveBalance { get; set; } = new();
        public ProjectPulseSummaryDto ProjectPulse { get; set; } = new();
    }

    public class EmployeeProfileDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string DepartmentName { get; set; } = string.Empty;
        public string? ProfileImageUrl { get; set; }
    }

    public class LeaveBalanceDto
    {
        public int TotalLeavesThisMonth { get; set; }
        public int TotalLeavesThisYear { get; set; }
        public int UpcomingLeaves { get; set; }
    }

    public class ProjectPulseSummaryDto
    {
        public int AssignedProjectsCount { get; set; }
        public int PendingRequestsCount { get; set; }
        public int AvailableProjectsCount { get; set; }
    }
}
