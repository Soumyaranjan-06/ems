namespace EmployeeManagement.Models
{
    public class WorkingStatus
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public Employee? Employee { get; set; }
        public string Status { get; set; } = "In Office"; // "On Leave", "Work From Home", "In Office"
        public DateTime Date { get; set; }
        public string? Remarks { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        
        // Project-based working status (optional)
        public int? ProjectId { get; set; }
        public Project? Project { get; set; }
    }
}
