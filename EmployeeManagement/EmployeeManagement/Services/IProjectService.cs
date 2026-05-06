using EmployeeManagement.Models;

namespace EmployeeManagement.Services
{
    public interface IProjectService
    {
        Task<List<ProjectDto>> GetAllProjectsAsync();
        Task<ProjectDto?> GetProjectByIdAsync(int projectId);
        Task<ProjectDto> CreateProjectAsync(CreateProjectDto dto);
        Task<ProjectDto?> UpdateProjectAsync(int projectId, UpdateProjectDto dto);
        Task<bool> DeleteProjectAsync(int projectId);
        Task<List<ProjectEmployeeDto>> GetProjectEmployeesAsync(int projectId);
        Task<ProjectEmployeeDto> AssignEmployeeToProjectAsync(int projectId, int employeeId);
        Task<bool> UnassignEmployeeFromProjectAsync(int projectId, int employeeId);
        Task<List<ProjectDto>> GetEmployeeProjectsAsync(int employeeId);
        Task<bool> IsEmployeeAssignedToProjectAsync(int employeeId, int projectId);
    }
}
