using EmployeeManagement.Data;
using EmployeeManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Utilities
{
    public class DbSeeder
    {
        public static async Task SeedAdminAsync(ApplicationDbContext context)
        {
            try
            {
                await context.Database.EnsureCreatedAsync();

                if (!await context.Admins.AnyAsync())
                {
                    var admin = new Admin
                    {
                        Name = "System Admin",
                        Email = "admin@cozentus.com",
                        Password = PasswordHasher.HashPassword("admin123"),
                        Role = "Admin",
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    };

                    await context.Admins.AddAsync(admin);
                    await context.SaveChangesAsync();
                }

                if (!await context.ProjectAdmins.AnyAsync())
                {
                    var projectAdmin = new ProjectAdmin
                    {
                        Name = "Project Administrator",
                        Email = "projectadmin@cozentus.com",
                        Password = PasswordHasher.HashPassword("admin123"),
                        Role = "ProjectAdmin",
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    };

                    await context.ProjectAdmins.AddAsync(projectAdmin);
                    await context.SaveChangesAsync();
                }
            }
            catch
            {
                throw;
            }
        }
    }
}