using EmployeeManagement.Models;

namespace EmployeeManagement.Services
{
    public interface IProjectRequestService
    {
        Task<List<ProjectRequestDto>> GetEmployeeRequestsAsync(int employeeId);
        Task<List<ProjectRequestDto>> GetPendingRequestsForProjectAdminAsync();
        Task<ProjectRequestDto> SubmitProjectRequestAsync(int employeeId, int projectId, string? message);
        Task<List<ProjectRequestDto>> SubmitMultipleProjectRequestsAsync(int employeeId, List<int> projectIds, string? message);
        Task<ProjectRequestDto?> ApproveRequestAsync(int requestId, int projectAdminId);
        Task<ProjectRequestDto?> RejectRequestAsync(int requestId, int projectAdminId, string? reason);
        Task<ProjectRequestDto?> GetRequestByIdAsync(int requestId);
        Task<bool> HasPendingRequestAsync(int employeeId, int projectId);
    }
}
