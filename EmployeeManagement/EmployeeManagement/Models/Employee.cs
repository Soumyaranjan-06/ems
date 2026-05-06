namespace EmployeeManagement.Models
{
    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty; 
        public decimal Salary { get; set; }
        public string? ProfileImageUrl { get; set; }
        
        // REMOVED: DocumentUrls, Designation, ManagerId, Manager, Reportees
        
        public int DepartmentId { get; set; }
        public Department? Department { get; set; }
        public string Role { get; set; } = "Employee";
        
        // New fields for soft delete and tracking
        public bool IsActive { get; set; } = true;
        public bool IsDeleted { get; set; } = false;
        public DateTime? DeletedAt { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        
        // Navigation properties
        public ICollection<ProjectEmployee>? ProjectEmployees { get; set; }
    }
}
