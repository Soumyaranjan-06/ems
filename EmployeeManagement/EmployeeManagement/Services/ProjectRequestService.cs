using EmployeeManagement.Data;
using EmployeeManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Services
{
    public class ProjectRequestService : IProjectRequestService
    {
        private readonly ApplicationDbContext _context;
        private readonly IProjectService _projectService;
        private readonly ILogger<ProjectRequestService> _logger;

        public ProjectRequestService(
            ApplicationDbContext context,
            IProjectService projectService,
            ILogger<ProjectRequestService> logger)
        {
            _context = context;
            _projectService = projectService;
            _logger = logger;
        }

        public async Task<List<ProjectRequestDto>> GetEmployeeRequestsAsync(int employeeId)
        {
            return await _context.ProjectRequests
                .AsNoTracking()
                .Where(pr => pr.EmployeeId == employeeId)
                .OrderByDescending(pr => pr.RequestedAt)
                .Select(pr => new ProjectRequestDto
                {
                    Id = pr.Id,
                    EmployeeId = pr.EmployeeId,
                    EmployeeName = pr.Employee.Name,
                    EmployeeEmail = pr.Employee.Email,
                    DepartmentName = pr.Employee.Department.Name,
                    ProjectId = pr.ProjectId,
                    ProjectName = pr.Project.Name,
                    ProjectDescription = pr.Project.Description,
                    Status = pr.Status,
                    RequestMessage = pr.RequestMessage,
                    RequestedAt = pr.RequestedAt,
                    ReviewedBy = pr.ReviewedBy,
                    ReviewedByName = pr.Reviewer.Name,
                    ReviewedAt = pr.ReviewedAt,
                    RejectionReason = pr.RejectionReason
                })
                .ToListAsync();
        }

        public async Task<List<ProjectRequestDto>> GetPendingRequestsForProjectAdminAsync()
        {
            return await _context.ProjectRequests
                .AsNoTracking()
                .Where(pr => pr.Status == "Pending")
                .OrderBy(pr => pr.RequestedAt)
                .Select(pr => new ProjectRequestDto
                {
                    Id = pr.Id,
                    EmployeeId = pr.EmployeeId,
                    EmployeeName = pr.Employee.Name,
                    EmployeeEmail = pr.Employee.Email,
                    DepartmentName = pr.Employee.Department.Name,
                    ProjectId = pr.ProjectId,
                    ProjectName = pr.Project.Name,
                    ProjectDescription = pr.Project.Description,
                    Status = pr.Status,
                    RequestMessage = pr.RequestMessage,
                    RequestedAt = pr.RequestedAt,
                    ReviewedBy = pr.ReviewedBy,
                    ReviewedByName = pr.Reviewer.Name,
                    ReviewedAt = pr.ReviewedAt,
                    RejectionReason = pr.RejectionReason
                })
                .ToListAsync();
        }

        public async Task<ProjectRequestDto> SubmitProjectRequestAsync(int employeeId, int projectId, string? message)
        {
            try
            {
                var employeeExists = await _context.Employees
                    .AnyAsync(e => e.Id == employeeId && e.IsActive && !e.IsDeleted);

                if (!employeeExists)
                    throw new ArgumentException("Employee not found");

                var projectExists = await _context.Projects
                    .AnyAsync(p => p.Id == projectId && p.IsActive);

                if (!projectExists)
                    throw new ArgumentException("Project not found");

                var isAssigned = await _projectService
                    .IsEmployeeAssignedToProjectAsync(employeeId, projectId);

                if (isAssigned)
                    throw new InvalidOperationException("Already assigned to this project");

                var hasPending = await HasPendingRequestAsync(employeeId, projectId);
                if (hasPending)
                    throw new InvalidOperationException("Pending request already exists");

                var request = new ProjectRequest
                {
                    EmployeeId = employeeId,
                    ProjectId = projectId,
                    Status = "Pending",
                    RequestMessage = message,
                    RequestedAt = DateTime.UtcNow
                };

                _context.ProjectRequests.Add(request);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Project request created: Employee {EmployeeId}", employeeId);

                return await GetRequestByIdAsync(request.Id)
                    ?? throw new Exception("Failed to retrieve request");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error submitting project request");
                throw;
            }
        }

        public async Task<List<ProjectRequestDto>> SubmitMultipleProjectRequestsAsync(int employeeId, List<int> projectIds, string? message)
        {
            var results = new List<ProjectRequestDto>();

            foreach (var projectId in projectIds)
            {
                var exists = await HasPendingRequestAsync(employeeId, projectId);
                if (exists) continue;

                var isAssigned = await _projectService.IsEmployeeAssignedToProjectAsync(employeeId, projectId);
                if (isAssigned) continue;

                try
                {
                    var request = await SubmitProjectRequestAsync(employeeId, projectId, message);
                    results.Add(request);
                }
                catch
                {
                    continue;
                }
            }

            return results;
        }

        public async Task<ProjectRequestDto?> ApproveRequestAsync(int requestId, int projectAdminId)
        {
            try
            {
                var request = await _context.ProjectRequests
                    .FirstOrDefaultAsync(r => r.Id == requestId);

                if (request == null)
                    return null;

                if (request.Status != "Pending")
                    throw new InvalidOperationException("Only pending requests can be approved");

                var adminExists = await _context.ProjectAdmins
                    .AnyAsync(a => a.Id == projectAdminId);

                if (!adminExists)
                    throw new ArgumentException("Project Admin not found");

                try
                {
                    await _projectService.AssignEmployeeToProjectAsync(
                        request.ProjectId,
                        request.EmployeeId);
                }
                catch { }

                request.Status = "Approved";
                request.ReviewedBy = projectAdminId;
                request.ReviewedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                return await GetRequestByIdAsync(requestId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error approving request {RequestId}", requestId);
                throw;
            }
        }

        public async Task<ProjectRequestDto?> RejectRequestAsync(int requestId, int projectAdminId, string? reason)
        {
            var request = await _context.ProjectRequests
                .FirstOrDefaultAsync(r => r.Id == requestId);

            if (request == null)
                return null;

            if (request.Status != "Pending")
                throw new InvalidOperationException("Only pending requests can be rejected");

            var adminExists = await _context.ProjectAdmins
                .AnyAsync(a => a.Id == projectAdminId);

            if (!adminExists)
                throw new ArgumentException("Project Admin not found");

            request.Status = "Rejected";
            request.ReviewedBy = projectAdminId;
            request.ReviewedAt = DateTime.UtcNow;
            request.RejectionReason = reason;

            await _context.SaveChangesAsync();

            return await GetRequestByIdAsync(requestId);
        }

        public async Task<ProjectRequestDto?> GetRequestByIdAsync(int requestId)
        {
            return await _context.ProjectRequests
                .AsNoTracking()
                .Where(pr => pr.Id == requestId)
                .Select(pr => new ProjectRequestDto
                {
                    Id = pr.Id,
                    EmployeeId = pr.EmployeeId,
                    EmployeeName = pr.Employee.Name,
                    EmployeeEmail = pr.Employee.Email,
                    DepartmentName = pr.Employee.Department.Name,
                    ProjectId = pr.ProjectId,
                    ProjectName = pr.Project.Name,
                    ProjectDescription = pr.Project.Description,
                    Status = pr.Status,
                    RequestMessage = pr.RequestMessage,
                    RequestedAt = pr.RequestedAt,
                    ReviewedBy = pr.ReviewedBy,
                    ReviewedByName = pr.Reviewer.Name,
                    ReviewedAt = pr.ReviewedAt,
                    RejectionReason = pr.RejectionReason
                })
                .FirstOrDefaultAsync();
        }

        public async Task<bool> HasPendingRequestAsync(int employeeId, int projectId)
        {
            return await _context.ProjectRequests
                .AsNoTracking()
                .AnyAsync(pr =>
                    pr.EmployeeId == employeeId &&
                    pr.ProjectId == projectId &&
                    pr.Status == "Pending");
        }
    }
}