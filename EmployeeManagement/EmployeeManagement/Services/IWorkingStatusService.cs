using EmployeeManagement.Models;

namespace EmployeeManagement.Services
{
    public interface IWorkingStatusService
    {
        Task<List<WorkingStatusDto>> GetAllStatusesAsync();
        Task<List<WorkingStatusDto>> GetStatusesByDateAsync(DateTime date);
        Task<WorkingStatusDto?> GetEmployeeStatusAsync(int employeeId, DateTime date);
        Task<WorkingStatusDto> CreateStatusAsync(CreateWorkingStatusDto dto);
        Task<WorkingStatusDto?> UpdateStatusAsync(int id, UpdateWorkingStatusDto dto);
        Task<bool> DeleteStatusAsync(int id);
    }
}
