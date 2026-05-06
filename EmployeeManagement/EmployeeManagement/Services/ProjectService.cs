using EmployeeManagement.Data;
using EmployeeManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Services
{
    public class ProjectService : IProjectService
    {
        private readonly ApplicationDbContext _context;

        public ProjectService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<ProjectDto>> GetAllProjectsAsync()
        {
            return await _context.Projects
                .AsNoTracking()
                .Where(p => p.IsActive)
                .OrderByDescending(p => p.CreatedAt)
                .Select(p => new ProjectDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    ProjectAdminId = p.ProjectAdminId,
                    ProjectAdminName = p.ProjectAdmin.Name,
                    StartDate = p.StartDate,
                    EndDate = p.EndDate,
                    Status = p.Status,
                    IsActive = p.IsActive,
                    CreatedAt = p.CreatedAt,
                    UpdatedAt = p.UpdatedAt,

                    EmployeeCount = p.ProjectEmployees.Count(pe => pe.IsActive)
                })
                .ToListAsync();
        }

        public async Task<ProjectDto?> GetProjectByIdAsync(int projectId)
        {
            return await _context.Projects
                .AsNoTracking()
                .Where(p => p.Id == projectId && p.IsActive)
                .Select(p => new ProjectDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    ProjectAdminId = p.ProjectAdminId,
                    ProjectAdminName = p.ProjectAdmin.Name,
                    StartDate = p.StartDate,
                    EndDate = p.EndDate,
                    Status = p.Status,
                    IsActive = p.IsActive,
                    CreatedAt = p.CreatedAt,
                    UpdatedAt = p.UpdatedAt,

                    EmployeeCount = p.ProjectEmployees.Count(pe => pe.IsActive),

                    Employees = p.ProjectEmployees
                        .Where(pe => pe.IsActive)
                        .Select(pe => new ProjectEmployeeDto
                        {
                            Id = pe.Id,
                            ProjectId = pe.ProjectId,
                            ProjectName = p.Name,
                            EmployeeId = pe.EmployeeId,
                            EmployeeName = pe.Employee.Name,
                            EmployeeEmail = pe.Employee.Email,
                            DepartmentName = pe.Employee.Department.Name,
                            AssignedDate = pe.AssignedDate,
                            IsActive = pe.IsActive
                        }).ToList()
                })
                .FirstOrDefaultAsync();
        }

        public async Task<ProjectDto> CreateProjectAsync(CreateProjectDto dto)
        {
            var exists = await _context.ProjectAdmins
                .AnyAsync(pa => pa.Id == dto.ProjectAdminId);

            if (!exists)
                throw new ArgumentException("Project Admin not found");

            var project = new Project
            {
                Name = dto.Name,
                Description = dto.Description,
                ProjectAdminId = dto.ProjectAdminId,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                Status = dto.Status ?? "Active",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            _context.Projects.Add(project);
            await _context.SaveChangesAsync();

            return await GetProjectByIdAsync(project.Id)
                ?? throw new Exception("Failed to retrieve created project");
        }

        public async Task<ProjectDto?> UpdateProjectAsync(int projectId, UpdateProjectDto dto)
        {
            var project = await _context.Projects
                .FirstOrDefaultAsync(p => p.Id == projectId && p.IsActive);

            if (project == null)
                return null;

            if (!string.IsNullOrWhiteSpace(dto.Name))
                project.Name = dto.Name;

            if (!string.IsNullOrWhiteSpace(dto.Description))
                project.Description = dto.Description;

            if (dto.StartDate.HasValue)
                project.StartDate = dto.StartDate.Value;

            if (dto.EndDate.HasValue)
                project.EndDate = dto.EndDate;

            if (!string.IsNullOrWhiteSpace(dto.Status))
                project.Status = dto.Status;

            project.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return await GetProjectByIdAsync(projectId);
        }

        public async Task<bool> DeleteProjectAsync(int projectId)
        {
            var project = await _context.Projects
                .FirstOrDefaultAsync(p => p.Id == projectId);

            if (project == null || !project.IsActive)
                return false;

            project.IsActive = false;
            project.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<ProjectEmployeeDto>> GetProjectEmployeesAsync(int projectId)
        {
            return await _context.ProjectEmployees
                .AsNoTracking()
                .Where(pe => pe.ProjectId == projectId && pe.IsActive)
                .Select(pe => new ProjectEmployeeDto
                {
                    Id = pe.Id,
                    ProjectId = pe.ProjectId,
                    ProjectName = pe.Project.Name,
                    EmployeeId = pe.EmployeeId,
                    EmployeeName = pe.Employee.Name,
                    EmployeeEmail = pe.Employee.Email,
                    DepartmentName = pe.Employee.Department.Name,
                    AssignedDate = pe.AssignedDate,
                    IsActive = pe.IsActive
                })
                .ToListAsync();
        }

        public async Task<ProjectEmployeeDto> AssignEmployeeToProjectAsync(int projectId, int employeeId)
        {
            var exists = await _context.ProjectEmployees
                .AnyAsync(pe => pe.ProjectId == projectId && pe.EmployeeId == employeeId && pe.IsActive);

            if (exists)
                throw new InvalidOperationException("Employee already assigned");

            var project = await _context.Projects
                .FirstOrDefaultAsync(p => p.Id == projectId && p.IsActive);

            if (project == null)
                throw new ArgumentException("Project not found");

            var employee = await _context.Employees
                .Include(e => e.Department)
                .FirstOrDefaultAsync(e => e.Id == employeeId && e.IsActive && !e.IsDeleted);

            if (employee == null)
                throw new ArgumentException("Employee not found");

            var assignment = new ProjectEmployee
            {
                ProjectId = projectId,
                EmployeeId = employeeId,
                AssignedDate = DateTime.UtcNow,
                IsActive = true
            };

            _context.ProjectEmployees.Add(assignment);
            await _context.SaveChangesAsync();

            return new ProjectEmployeeDto
            {
                Id = assignment.Id,
                ProjectId = projectId,
                ProjectName = project.Name,
                EmployeeId = employeeId,
                EmployeeName = employee.Name,
                EmployeeEmail = employee.Email,
                DepartmentName = employee.Department?.Name ?? "",
                AssignedDate = assignment.AssignedDate,
                IsActive = true
            };
        }

        public async Task<bool> UnassignEmployeeFromProjectAsync(int projectId, int employeeId)
        {
            var assignment = await _context.ProjectEmployees
                .FirstOrDefaultAsync(pe => pe.ProjectId == projectId && pe.EmployeeId == employeeId && pe.IsActive);

            if (assignment == null)
                return false;

            assignment.IsActive = false;
            assignment.RemovedDate = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<ProjectDto>> GetEmployeeProjectsAsync(int employeeId)
        {
            return await _context.ProjectEmployees
                .AsNoTracking()
                .Where(pe => pe.EmployeeId == employeeId && pe.IsActive && pe.Project.IsActive)
                .Select(pe => new ProjectDto
                {
                    Id = pe.Project.Id,
                    Name = pe.Project.Name,
                    Description = pe.Project.Description,
                    ProjectAdminId = pe.Project.ProjectAdminId,
                    ProjectAdminName = pe.Project.ProjectAdmin.Name,
                    StartDate = pe.Project.StartDate,
                    EndDate = pe.Project.EndDate,
                    Status = pe.Project.Status,
                    IsActive = pe.Project.IsActive,
                    CreatedAt = pe.Project.CreatedAt,
                    UpdatedAt = pe.Project.UpdatedAt,
                    EmployeeCount = pe.Project.ProjectEmployees.Count(x => x.IsActive)
                })
                .ToListAsync();
        }

        public async Task<bool> IsEmployeeAssignedToProjectAsync(int employeeId, int projectId)
        {
            return await _context.ProjectEmployees
                .AsNoTracking()
                .AnyAsync(pe =>
                    pe.EmployeeId == employeeId &&
                    pe.ProjectId == projectId &&
                    pe.IsActive);
        }
    }
}