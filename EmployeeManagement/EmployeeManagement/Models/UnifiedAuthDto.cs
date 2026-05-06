namespace EmployeeManagement.Models
{
    public class UnifiedLoginDto
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }

    public class UnifiedAuthResponseDto
    {
        public string Status { get; set; }
        public string Message { get; set; }
        public UnifiedAuthDataDto? Data { get; set; }
    }

    public class UnifiedAuthDataDto
    {
        public string UserId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string UserType { get; set; } // 'Admin', 'ProjectAdmin', or 'Employee'
        public string? Role { get; set; } // 'Admin', 'ProjectAdmin', or 'Employee'
        public string? ProfileUrl { get; set; } // Profile image URL
        public string AccessToken { get; set; }
        public string RefreshToken { get; set; }
        public int ExpiresIn { get; set; }
    }

    public class AdminDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class CreateAdminDto
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
    }

    public class UpdateAdminDto
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string? Password { get; set; } // Optional - only if changing password
    }
}
