using EmployeeManagement.Data;
using EmployeeManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Services
{
    public class ProjectAdminService : IProjectAdminService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ProjectAdminService> _logger;

        public ProjectAdminService(
            ApplicationDbContext context,
            ILogger<ProjectAdminService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<List<ProjectAdminDto>> GetAllProjectAdminsAsync()
        {
            return await _context.ProjectAdmins
                .AsNoTracking()
                .Where(pa => pa.IsActive)
                .OrderBy(pa => pa.Name)
                .Select(pa => new ProjectAdminDto
                {
                    Id = pa.Id,
                    Name = pa.Name,
                    Email = pa.Email,
                    Role = pa.Role,
                    ProfileImageUrl = pa.ProfileImageUrl,
                    IsActive = pa.IsActive,
                    CreatedAt = pa.CreatedAt,
                    UpdatedAt = pa.UpdatedAt,
                    ProjectCount = pa.Projects.Count(p => p.IsActive)
                })
                .ToListAsync();
        }

        public async Task<ProjectAdminDto?> GetProjectAdminByIdAsync(int id)
        {
            return await _context.ProjectAdmins
                .AsNoTracking()
                .Where(pa => pa.Id == id && pa.IsActive)
                .Select(pa => new ProjectAdminDto
                {
                    Id = pa.Id,
                    Name = pa.Name,
                    Email = pa.Email,
                    Role = pa.Role,
                    ProfileImageUrl = pa.ProfileImageUrl,
                    IsActive = pa.IsActive,
                    CreatedAt = pa.CreatedAt,
                    UpdatedAt = pa.UpdatedAt,
                    ProjectCount = pa.Projects.Count(p => p.IsActive)
                })
                .FirstOrDefaultAsync();
        }

        public async Task<ProjectAdmin> CreateProjectAdminAsync(string name, string email, string password)
        {
            try
            {
                var exists = await _context.ProjectAdmins
                    .AnyAsync(pa => pa.Email == email);

                if (exists)
                    throw new InvalidOperationException("A Project Admin with this email already exists");

                var projectAdmin = new ProjectAdmin
                {
                    Name = name,
                    Email = email,
                    Password = BCrypt.Net.BCrypt.HashPassword(password),
                    Role = "ProjectAdmin",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };

                _context.ProjectAdmins.Add(projectAdmin);
                await _context.SaveChangesAsync();

                _logger.LogInformation("ProjectAdmin created: {Email}", email);

                return projectAdmin;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating ProjectAdmin: {Email}", email);
                throw;
            }
        }

        public async Task<ProjectAdmin?> UpdateProjectAdminAsync(int id, string name, string email, string? password)
        {
            try
            {
                var projectAdmin = await _context.ProjectAdmins
                    .FirstOrDefaultAsync(pa => pa.Id == id && pa.IsActive);

                if (projectAdmin == null)
                    return null;

                var emailExists = await _context.ProjectAdmins
                    .AnyAsync(pa => pa.Email == email && pa.Id != id);

                if (emailExists)
                    throw new InvalidOperationException("A Project Admin with this email already exists");

                projectAdmin.Name = name;
                projectAdmin.Email = email;

                if (!string.IsNullOrWhiteSpace(password))
                {
                    projectAdmin.Password = BCrypt.Net.BCrypt.HashPassword(password);
                }

                projectAdmin.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                _logger.LogInformation("ProjectAdmin updated: {Id}", id);

                return projectAdmin;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating ProjectAdmin Id: {Id}", id);
                throw;
            }
        }

        public async Task<bool> DeleteProjectAdminAsync(int id)
        {
            try
            {
                var projectAdmin = await _context.ProjectAdmins
                    .FirstOrDefaultAsync(pa => pa.Id == id);

                if (projectAdmin == null || !projectAdmin.IsActive)
                    return false;

                projectAdmin.IsActive = false;
                projectAdmin.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                _logger.LogInformation("ProjectAdmin soft deleted: {Id}", id);

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting ProjectAdmin Id: {Id}", id);
                throw;
            }
        }

        public async Task<ProjectAdmin?> GetByEmailAsync(string email)
        {
            return await _context.ProjectAdmins
                .AsNoTracking()
                .FirstOrDefaultAsync(pa => pa.Email == email && pa.IsActive);
        }

        public async Task<bool> ValidateCredentialsAsync(string email, string password)
        {
            var projectAdmin = await _context.ProjectAdmins
                .AsNoTracking()
                .FirstOrDefaultAsync(pa => pa.Email == email && pa.IsActive);

            if (projectAdmin == null)
                return false;

            return BCrypt.Net.BCrypt.Verify(password, projectAdmin.Password);
        }
    }
}