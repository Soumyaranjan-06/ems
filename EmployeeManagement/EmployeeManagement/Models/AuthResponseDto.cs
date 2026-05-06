namespace EmployeeManagement.Models
{
    public class AuthResponseDto
    {
        public string Status { get; set; }
        public string Message { get; set; }
        public AuthDataDto? Data { get; set; }
    }

    public class AuthDataDto
    {
        public string EmployeeId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
        public string? Designation { get; set; }
        public string? ProfileUrl { get; set; }
        public string AccessToken { get; set; }
        public string RefreshToken { get; set; }
        public int ExpiresIn { get; set; } // in seconds
    }
}
