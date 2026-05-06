using EmployeeManagement.Models;

namespace EmployeeManagement.Services
{
    public interface IEmployeeService
    {
        Task<List<EmployeeDto>> GetAllAsync();
        Task<EmployeeDto?> GetByIdAsync(int id);
        Task<EmployeeDto> CreateAsync(Employee employee, IFormFile profileImage, List<IFormFile> documents);
        Task<EmployeeDto?> UpdateAsync(int id, Employee employee, IFormFile profileImage, List<IFormFile> documents);
        Task<bool> DeleteAsync(int id);
        Task<List<Department>> DepartmentList();
    }
}
