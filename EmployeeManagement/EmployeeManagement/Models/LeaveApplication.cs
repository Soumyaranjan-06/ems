namespace EmployeeManagement.Models
{
    public class LeaveApplication
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public string? LeaveType { get; set; } // Optional: Sick Leave, Casual Leave, Vacation, etc.
        public string Reason { get; set; } = string.Empty;
        public string Status { get; set; } = "Approved"; // Always 'Approved' (auto-approved for employees)
        public DateTime AppliedAt { get; set; } = DateTime.UtcNow;
        public int? ApprovedBy { get; set; } // Null for auto-approved leaves
        public DateTime? ApprovedAt { get; set; }

        // Navigation properties
        public Employee? Employee { get; set; }
        public Employee? Approver { get; set; }
    }
}
