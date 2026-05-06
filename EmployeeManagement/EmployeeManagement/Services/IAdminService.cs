using EmployeeManagement.Models;

namespace EmployeeManagement.Services
{
    public interface IAdminService
    {
        Task<List<Admin>> GetAllAdminsAsync();
        Task<Admin?> GetAdminByIdAsync(int id);
        Task<Admin?> GetAdminByEmailAsync(string email);
        Task<Admin> CreateAdminAsync(string name, string email, string password);
        Task<Admin?> UpdateAdminAsync(int id, string name, string email, string? password);
        Task<bool> DeleteAdminAsync(int id);
    }
}
