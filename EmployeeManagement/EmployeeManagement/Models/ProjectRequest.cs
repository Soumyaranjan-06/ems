namespace EmployeeManagement.Models
{
    public class ProjectRequest
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public Employee? Employee { get; set; }
        public int ProjectId { get; set; }
        public Project? Project { get; set; }
        public string Status { get; set; } = "Pending"; // Pending, Approved, Rejected
        public string? RequestMessage { get; set; }
        public DateTime RequestedAt { get; set; } = DateTime.UtcNow;
        public int? ReviewedBy { get; set; } // ProjectAdminId
        public ProjectAdmin? Reviewer { get; set; }
        public DateTime? ReviewedAt { get; set; }
        public string? RejectionReason { get; set; }
    }
}
