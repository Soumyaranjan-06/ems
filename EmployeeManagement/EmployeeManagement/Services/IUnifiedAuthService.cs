using EmployeeManagement.Models;

namespace EmployeeManagement.Services
{
    public interface IUnifiedAuthService
    {
        Task<AuthResponseDto?> LoginAsync(string email, string password);
        Task<AuthResponseDto?> RefreshTokenAsync(string refreshToken);
        Task<bool> LogoutAsync(string refreshToken);
    }
}
