using EmployeeManagement.Data;
using EmployeeManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Services
{
    public class AdminService : IAdminService
    {
        private readonly ApplicationDbContext _context;

        public AdminService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Admin>> GetAllAdminsAsync()
        {
            try
            {
                return await _context.Admins
                    .AsNoTracking()
                    .OrderBy(a => a.Name)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                throw new Exception("Error fetching admins", ex);
            }
        }

        public async Task<Admin?> GetAdminByIdAsync(int id)
        {
            try
            {
                return await _context.Admins
                    .AsNoTracking()
                    .FirstOrDefaultAsync(a => a.Id == id);
            }
            catch (Exception ex)
            {
                throw new Exception("Error fetching admin by id", ex);
            }
        }

        public async Task<Admin?> GetAdminByEmailAsync(string email)
        {
            try
            {
                return await _context.Admins
                    .AsNoTracking()
                    .FirstOrDefaultAsync(a => a.Email == email);
            }
            catch (Exception ex)
            {
                throw new Exception("Error fetching admin by email", ex);
            }
        }

        public async Task<Admin> CreateAdminAsync(string name, string email, string password)
        {
            try
            {
                email = email.Trim().ToLower();

                var emailExists = await _context.Admins.AnyAsync(a => a.Email == email);
                if (emailExists)
                    throw new InvalidOperationException("Admin email already exists.");

                var employeeExists = await _context.Employees.AnyAsync(e => e.Email == email);
                if (employeeExists)
                    throw new InvalidOperationException("Email already used by employee.");

                var admin = new Admin
                {
                    Name = name,
                    Email = email,
                    Password = password,
                    CreatedAt = DateTime.UtcNow
                };

                _context.Admins.Add(admin);
                await _context.SaveChangesAsync();

                return admin;
            }
            catch (Exception ex)
            {
                throw new Exception("Error creating admin", ex);
            }
        }

        public async Task<Admin?> UpdateAdminAsync(int id, string name, string email, string? password)
        {
            try
            {
                var admin = await _context.Admins.FirstOrDefaultAsync(a => a.Id == id);
                if (admin == null)
                    return null;

                email = email.Trim().ToLower();

                if (admin.Email != email)
                {
                    var emailExists = await _context.Admins
                        .AnyAsync(a => a.Email == email && a.Id != id);

                    if (emailExists)
                        throw new InvalidOperationException("Admin email already exists.");

                    var employeeExists = await _context.Employees
                        .AnyAsync(e => e.Email == email);

                    if (employeeExists)
                        throw new InvalidOperationException("Email already used by employee.");
                }

                admin.Name = name;
                admin.Email = email;

                if (!string.IsNullOrEmpty(password))
                {
                    admin.Password = password;
                }

                admin.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                return admin;
            }
            catch (Exception ex)
            {
                throw new Exception("Error updating admin", ex);
            }
        }

        public async Task<bool> DeleteAdminAsync(int id)
        {
            try
            {
                var admin = await _context.Admins.FindAsync(id);
                if (admin == null)
                    return false;

                _context.Admins.Remove(admin);
                await _context.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Error deleting admin", ex);
            }
        }
    }
}