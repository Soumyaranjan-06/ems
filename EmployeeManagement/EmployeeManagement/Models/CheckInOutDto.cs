namespace EmployeeManagement.Models
{
    public class CheckInOutDto
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public DateTime Date { get; set; }
        public DateTime? CheckInTime { get; set; }
        public DateTime? CheckOutTime { get; set; }
        public string? WorkLocation { get; set; }
        public decimal? TotalHours { get; set; }
        public string Status { get; set; } // 'Checked In', 'Checked Out', 'Not Checked In'
    }

    public class CheckInRequestDto
    {
        public string WorkLocation { get; set; } // 'In Office' or 'Work From Home'
    }

    public class CheckOutRequestDto
    {
        // No additional fields needed, uses current time
    }
}
