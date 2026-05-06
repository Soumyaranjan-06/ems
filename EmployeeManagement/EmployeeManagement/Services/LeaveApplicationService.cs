using EmployeeManagement.Data;
using EmployeeManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Services
{
    public class LeaveApplicationService : ILeaveApplicationService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<LeaveApplicationService> _logger;

        public LeaveApplicationService(
            ApplicationDbContext context,
            ILogger<LeaveApplicationService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<LeaveApplication> ApplyLeaveAsync(int employeeId, DateTime fromDate, DateTime toDate, string reason)
        {
            try
            {
                if (fromDate > toDate)
                    throw new ArgumentException("From date cannot be after to date.");

                if (fromDate.Date < DateTime.Today)
                    throw new ArgumentException("Cannot apply leave for past dates.");

                var employeeExists = await _context.Employees
                    .AnyAsync(e => e.Id == employeeId && !e.IsDeleted);

                if (!employeeExists)
                    throw new InvalidOperationException("Employee not found.");

                var leaveApplication = new LeaveApplication
                {
                    EmployeeId = employeeId,
                    FromDate = fromDate.Date,
                    ToDate = toDate.Date,
                    Reason = reason,
                    Status = "Approved",
                    AppliedAt = DateTime.UtcNow,
                    ApprovedAt = DateTime.UtcNow
                };

                _context.LeaveApplications.Add(leaveApplication);
                await _context.SaveChangesAsync();

                _logger.LogInformation(
                    "Leave auto-approved for EmployeeId: {EmployeeId}", employeeId);

                return leaveApplication;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error applying leave for EmployeeId: {EmployeeId}", employeeId);

                throw;
            }
        }

        public async Task<LeaveApplication?> GetLeaveByIdAsync(int leaveId)
        {
            return await _context.LeaveApplications
                .AsNoTracking()
                .Include(l => l.Employee)
                    .ThenInclude(e => e!.Department)
                .Include(l => l.Approver)
                .FirstOrDefaultAsync(l => l.Id == leaveId);
        }

        public async Task<List<LeaveApplication>> GetEmployeeLeaveHistoryAsync(int employeeId)
        {
            return await _context.LeaveApplications
                .AsNoTracking()
                .Where(l => l.EmployeeId == employeeId)
                .OrderByDescending(l => l.AppliedAt)
                .ToListAsync();
        }

        public async Task<LeaveApplication?> ApproveLeaveAsync(int leaveId, int approverId)
        {
            return await GetLeaveByIdAsync(leaveId);
        }

        public async Task<LeaveApplication?> RejectLeaveAsync(int leaveId, int approverId)
        {
            return await GetLeaveByIdAsync(leaveId);
        }

        public async Task<List<LeaveApplication>> GetPendingLeavesForApprovalAsync(int managerId)
        {
            return new List<LeaveApplication>();
        }

        public async Task<List<LeaveApplication>> GetTeamLeaveStatusAsync(int managerId)
        {
            return new List<LeaveApplication>();
        }
    }
}