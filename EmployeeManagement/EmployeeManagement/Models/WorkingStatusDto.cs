namespace EmployeeManagement.Models
{
    public class WorkingStatusDto
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public string? Remarks { get; set; }
        public string? ProfileImageUrl { get; set; }
        public string DepartmentName { get; set; } = string.Empty;
        
        // Timing information from check-ins
        public DateTime? FirstCheckInTime { get; set; }
        public DateTime? LastCheckOutTime { get; set; }
        public decimal TotalHours { get; set; }
        public int CheckInCount { get; set; }
        public bool HasActiveCheckIn { get; set; }
    }

    public class CreateWorkingStatusDto
    {
        public int EmployeeId { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public string? Remarks { get; set; }
    }

    public class UpdateWorkingStatusDto
    {
        public string Status { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public string? Remarks { get; set; }
    }

    public class UpdateMyWorkingStatusDto
    {
        public string Status { get; set; } = string.Empty; // "In Office", "Work From Home", "On Leave"
        public DateTime Date { get; set; }
        public string? Remarks { get; set; }
    }
}
