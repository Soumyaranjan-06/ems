using EmployeeManagement.Models;

namespace EmployeeManagement.Services
{
    public interface ILeaveApplicationService
    {
        Task<LeaveApplication> ApplyLeaveAsync(int employeeId, DateTime fromDate, DateTime toDate, string reason);
        Task<LeaveApplication?> ApproveLeaveAsync(int leaveId, int approverId);
        Task<LeaveApplication?> RejectLeaveAsync(int leaveId, int approverId);
        Task<List<LeaveApplication>> GetEmployeeLeaveHistoryAsync(int employeeId);
        Task<List<LeaveApplication>> GetPendingLeavesForApprovalAsync(int managerId);
        Task<List<LeaveApplication>> GetTeamLeaveStatusAsync(int managerId);
        Task<LeaveApplication?> GetLeaveByIdAsync(int leaveId);
    }
}
