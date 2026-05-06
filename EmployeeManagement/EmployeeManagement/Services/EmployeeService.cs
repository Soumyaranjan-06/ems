using Azure.Messaging.ServiceBus;
using EmployeeManagement.Data;
using EmployeeManagement.Models;
using EmployeeManagement.Utilities;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;


namespace EmployeeManagement.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly ApplicationDbContext _context;
        private readonly IBlobService _blobService;
        private readonly ILogger<EmployeeService> _logger;
        private readonly ServiceBusSender _sender;

        public EmployeeService(
            ApplicationDbContext context, 
            IBlobService blobService, 
            ILogger<EmployeeService> logger,
            ServiceBusClient client)
        {
            _context = context;
            _blobService = blobService;
            _logger = logger;
            _sender = client.CreateSender("empqueue");
        }

        public async Task<List<EmployeeDto>> GetAllAsync()
        {
            return await _context.Employees
                .AsNoTracking()
                .Where(e => e.IsActive && !e.IsDeleted)
                .Select(e => new EmployeeDto
                {
                    Id = e.Id,
                    Name = e.Name,
                    Email = e.Email,
                    Salary = e.Salary,
                    ProfileImage = e.ProfileImageUrl,
                    DepartmentId = e.DepartmentId,
                    DepartmentName = e.Department != null ? e.Department.Name : "",
                    IsActive = e.IsActive,
                    IsDeleted = e.IsDeleted,
                    CreatedAt = e.CreatedAt,
                    UpdatedAt = e.UpdatedAt,

                    AssignedProjects = e.ProjectEmployees
                        .Where(pe => pe.IsActive)
                        .Select(pe => pe.Project.Name)
                        .ToList()
                })
                .ToListAsync();
        }

        public async Task<EmployeeDto?> GetByIdAsync(int id)
        {
            return await _context.Employees
                .AsNoTracking()
                .Where(e => e.Id == id && e.IsActive && !e.IsDeleted)
                .Select(e => new EmployeeDto
                {
                    Id = e.Id,
                    Name = e.Name,
                    Email = e.Email,
                    Salary = e.Salary,
                    ProfileImage = e.ProfileImageUrl,
                    DepartmentId = e.DepartmentId,
                    DepartmentName = e.Department != null ? e.Department.Name : "",
                    IsActive = e.IsActive,
                    IsDeleted = e.IsDeleted,
                    CreatedAt = e.CreatedAt,
                    UpdatedAt = e.UpdatedAt,

                    AssignedProjects = e.ProjectEmployees
                        .Where(pe => pe.IsActive)
                        .Select(pe => pe.Project.Name)
                        .ToList()
                })
                .FirstOrDefaultAsync();
        }
        public async Task<EmployeeDto> CreateAsync(Employee employee, IFormFile profileImage, List<IFormFile> documents)
        {
            try
            {
                var deptExists = await _context.Departments
                    .AnyAsync(d => d.Id == employee.DepartmentId);

                if (!deptExists)
                    throw new Exception("Invalid DepartmentId");

                var emailExists = await _context.Employees
                    .AnyAsync(e => e.Email == employee.Email);

                if (emailExists)
                    throw new Exception("Email already exists");

                var plainPassword = employee.Password;

                employee.Role = "Employee";
                employee.IsActive = true;
                employee.IsDeleted = false;
                employee.CreatedAt = DateTime.UtcNow;
                employee.Password = PasswordHasher.HashPassword(employee.Password);

                if (profileImage != null)
                {
                    employee.ProfileImageUrl = await _blobService.UploadProfileImageAsync(profileImage);
                }

                _context.Employees.Add(employee);
                await _context.SaveChangesAsync();

                var message = new EmployeeMessage
                {
                    Name = employee.Name,
                    Email = employee.Email,
                    Password = plainPassword
                };

                await _sender.SendMessageAsync(
                    new ServiceBusMessage(JsonSerializer.Serialize(message))
                );

                return await GetByIdAsync(employee.Id)
                    ?? throw new Exception("Failed to retrieve created employee");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while creating employee: {Email}", employee.Email);
                throw;
            }
        }

        public async Task<EmployeeDto?> UpdateAsync(int id, Employee updated, IFormFile profileImage, List<IFormFile> documents)
        {
            try
            {
                var emp = await _context.Employees
                    .FirstOrDefaultAsync(e => e.Id == id && !e.IsDeleted);

                if (emp == null)
                    return null;

                var emailExists = await _context.Employees
                    .AnyAsync(e => e.Email == updated.Email && e.Id != id);

                if (emailExists)
                    throw new Exception("Email already exists");

                emp.Name = updated.Name;
                emp.Email = updated.Email;
                emp.Salary = updated.Salary;
                emp.DepartmentId = updated.DepartmentId;
                emp.Role = "Employee";
                emp.UpdatedAt = DateTime.UtcNow;

                if (!string.IsNullOrWhiteSpace(updated.Password))
                {
                    emp.Password = PasswordHasher.HashPassword(updated.Password);
                }

                if (profileImage != null)
                {
                    if (!string.IsNullOrEmpty(emp.ProfileImageUrl))
                    {
                        await _blobService.DeleteFileAsync(emp.ProfileImageUrl);
                    }

                    emp.ProfileImageUrl = await _blobService.UploadProfileImageAsync(profileImage);
                }

                await _context.SaveChangesAsync();

                return await GetByIdAsync(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while updating employee Id: {Id}", id);
                throw;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                var emp = await _context.Employees
                    .FirstOrDefaultAsync(e => e.Id == id);

                if (emp == null || emp.IsDeleted)
                    return false;

                emp.IsDeleted = true;
                emp.IsActive = false;
                emp.DeletedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting employee Id: {Id}", id);
                throw;
            }
        }

        public async Task<List<Department>> DepartmentList()
        {
            return await _context.Departments
                .AsNoTracking()
                .OrderBy(d => d.Name)
                .ToListAsync();
        }
    }
}
