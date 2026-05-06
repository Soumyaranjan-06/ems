namespace EmployeeManagement.Models
{
    public class CheckInOut
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public DateTime Date { get; set; }
        public DateTime? CheckInTime { get; set; }
        public DateTime? CheckOutTime { get; set; }
        public string? WorkLocation { get; set; } // 'In Office' or 'Work From Home'
        public decimal? TotalHours { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        
        // Project-based check-in (optional)
        public int? ProjectId { get; set; }
        public Project? Project { get; set; }

        // Navigation property
        public Employee? Employee { get; set; }
    }
}
