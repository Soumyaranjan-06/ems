namespace EmployeeManagement.Models
{
    // Project Admin DTOs
    public class ProjectAdminDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = "ProjectAdmin";
        public string? ProfileImageUrl { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public int ProjectCount { get; set; }
    }

    public class CreateProjectAdminDto
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class UpdateProjectAdminDto
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Password { get; set; } // Optional
    }

    // Project DTOs
    public class ProjectDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int ProjectAdminId { get; set; }
        public string ProjectAdminName { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string Status { get; set; } = "Active";
        public bool IsActive { get; set; }
        public int EmployeeCount { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public List<ProjectEmployeeDto> Employees { get; set; } = new();
    }

    public class CreateProjectDto
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int ProjectAdminId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? Status { get; set; }
    }

    public class UpdateProjectDto
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? Status { get; set; }
    }

    // Project Employee DTOs
    public class ProjectEmployeeDto
    {
        public int Id { get; set; }
        public int ProjectId { get; set; }
        public string ProjectName { get; set; } = string.Empty;
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; } = string.Empty;
        public string EmployeeEmail { get; set; } = string.Empty;
        public string DepartmentName { get; set; } = string.Empty;
        public string? ProfileImageUrl { get; set; }
        public DateTime AssignedDate { get; set; }
        public bool IsActive { get; set; }
    }

    public class AssignEmployeeToProjectDto
    {
        public int ProjectId { get; set; }
        public int EmployeeId { get; set; }
    }

    public class RemoveEmployeeFromProjectDto
    {
        public int ProjectId { get; set; }
        public int EmployeeId { get; set; }
    }

    // Talent Nexus DTOs
    public class EmployeeSearchDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string DepartmentName { get; set; } = string.Empty;
        public string? ProfileImageUrl { get; set; }
        public List<string> CurrentProjects { get; set; } = new();
        public bool IsAvailable { get; set; } // Not assigned to any project
    }

    // Project Request DTOs
    public class ProjectRequestDto
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; } = string.Empty;
        public string EmployeeEmail { get; set; } = string.Empty;
        public string DepartmentName { get; set; } = string.Empty;
        public int ProjectId { get; set; }
        public string ProjectName { get; set; } = string.Empty;
        public string ProjectDescription { get; set; } = string.Empty;
        public string Status { get; set; } = "Pending";
        public string? RequestMessage { get; set; }
        public DateTime RequestedAt { get; set; }
        public int? ReviewedBy { get; set; }
        public string? ReviewedByName { get; set; }
        public DateTime? ReviewedAt { get; set; }
        public string? RejectionReason { get; set; }
    }

    public class CreateProjectRequestDto
    {
        public int ProjectId { get; set; }
        public string? RequestMessage { get; set; }
    }

    public class ReviewProjectRequestDto
    {
        public int RequestId { get; set; }
        public string Action { get; set; } = "Approve"; // Approve or Reject
        public string? RejectionReason { get; set; }
    }

    // Project Portfolio DTOs
    public class ProjectPortfolioDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Status { get; set; } = "Active";
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int TotalEmployees { get; set; }
        public List<EmployeeBasicDto> AssignedEmployees { get; set; } = new();
    }

    public class EmployeeBasicDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? ProfileImageUrl { get; set; }
    }

    // Project Admin Working Status DTO
    public class ProjectAdminWorkingStatusDto
    {
        public DateTime Date { get; set; }
        public int TotalEmployees { get; set; }
        public int PresentCount { get; set; }
        public int AbsentCount { get; set; }
        public int OnLeaveCount { get; set; }
        public int InOfficeCount { get; set; }
        public int WorkFromHomeCount { get; set; }
        public List<EmployeeWorkingStatusDto> Employees { get; set; } = new();
    }

    public class EmployeeWorkingStatusDto
    {
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string DepartmentName { get; set; } = string.Empty;
        public string? ProfileImageUrl { get; set; }
        
        // Working Status
        public string WorkMode { get; set; } = "Absent"; // In Office, Work From Home, On Leave, Absent
        public DateTime? CheckInTime { get; set; }
        public DateTime? CheckOutTime { get; set; }
        public decimal TotalHours { get; set; }
        public bool HasActiveCheckIn { get; set; }
        
        // Project Info
        public string ProjectName { get; set; } = string.Empty;
        
        // Leave Info
        public bool OnLeave { get; set; }
        public string? LeaveReason { get; set; }
    }
}
