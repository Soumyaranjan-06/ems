namespace EmployeeManagement.Models
{
    public class RefreshToken
    {
        public int Id { get; set; }
        public int UserId { get; set; } // Can be AdminId or EmployeeId
        public string UserType { get; set; } // "Admin" or "Employee"
        public string Token { get; set; }
        public DateTime ExpiresAt { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public bool IsRevoked { get; set; }
    }
}
