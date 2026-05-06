using EmployeeManagement.Models;

namespace EmployeeManagement.Services
{
    public interface IProjectAdminService
    {
        Task<List<ProjectAdminDto>> GetAllProjectAdminsAsync();
        Task<ProjectAdminDto?> GetProjectAdminByIdAsync(int id);
        Task<ProjectAdmin> CreateProjectAdminAsync(string name, string email, string password);
        Task<ProjectAdmin?> UpdateProjectAdminAsync(int id, string name, string email, string? password);
        Task<bool> DeleteProjectAdminAsync(int id);
        Task<ProjectAdmin?> GetByEmailAsync(string email);
        Task<bool> ValidateCredentialsAsync(string email, string password);
    }
}
