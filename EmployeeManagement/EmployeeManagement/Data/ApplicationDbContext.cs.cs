using EmployeeManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Data
{
    public class ApplicationDbContext : DbContext  
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }


        public DbSet<Employee> Employees { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }
        public DbSet<WorkingStatus> WorkingStatuses { get; set; }
        public DbSet<Admin> Admins { get; set; }
        public DbSet<CheckInOut> CheckInOuts { get; set; }
        public DbSet<LeaveApplication> LeaveApplications { get; set; }
        
        // New tables for Project Admin functionality
        public DbSet<ProjectAdmin> ProjectAdmins { get; set; }
        public DbSet<Project> Projects { get; set; }
        public DbSet<ProjectEmployee> ProjectEmployees { get; set; }
        public DbSet<ProjectRequest> ProjectRequests { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Department seed data
            modelBuilder.Entity<Department>().HasData(
                new Department { Id = 1, Name = "IT" },
                new Department { Id = 2, Name = "HR" },
                new Department { Id = 3, Name = "Finance" },
                new Department { Id = 4, Name = "Sales" },
                new Department { Id = 5, Name = "Marketing" }
            );

            // REMOVED: Employee self-referencing relationship (Manager-Reportee)
            // This is no longer needed as we're removing Manager/Associate roles
            
            // Employee unique email
            modelBuilder.Entity<Employee>()
                .HasIndex(e => e.Email)
                .IsUnique();

            // WorkingStatus relationship
            modelBuilder.Entity<WorkingStatus>()
                .HasOne(ws => ws.Employee)
                .WithMany()
                .HasForeignKey(ws => ws.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<WorkingStatus>()
                .HasIndex(ws => new { ws.EmployeeId, ws.Date });

            // Admin unique email
            modelBuilder.Entity<Admin>()
                .HasIndex(a => a.Email)
                .IsUnique();

            // CheckInOut relationship
            modelBuilder.Entity<CheckInOut>()
                .HasOne(c => c.Employee)
                .WithMany()
                .HasForeignKey(c => c.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<CheckInOut>()
                .HasIndex(c => new { c.EmployeeId, c.Date });

            // LeaveApplication relationships
            modelBuilder.Entity<LeaveApplication>()
                .HasOne(l => l.Employee)
                .WithMany()
                .HasForeignKey(l => l.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<LeaveApplication>()
                .HasOne(l => l.Approver)
                .WithMany()
                .HasForeignKey(l => l.ApprovedBy)
                .OnDelete(DeleteBehavior.Restrict);
            
            // LeaveApplication index for better query performance
            modelBuilder.Entity<LeaveApplication>()
                .HasIndex(l => new { l.EmployeeId, l.FromDate, l.ToDate });

            // ===== NEW: Project Admin and Project Management Relationships =====
            
            // ProjectAdmin unique email
            modelBuilder.Entity<ProjectAdmin>()
                .HasIndex(pa => pa.Email)
                .IsUnique();
            
            // Project relationships
            modelBuilder.Entity<Project>()
                .HasOne(p => p.ProjectAdmin)
                .WithMany(pa => pa.Projects)
                .HasForeignKey(p => p.ProjectAdminId)
                .OnDelete(DeleteBehavior.Restrict);
            
            // ProjectEmployee relationships (Many-to-Many)
            modelBuilder.Entity<ProjectEmployee>()
                .HasOne(pe => pe.Project)
                .WithMany(p => p.ProjectEmployees)
                .HasForeignKey(pe => pe.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);
            
            modelBuilder.Entity<ProjectEmployee>()
                .HasOne(pe => pe.Employee)
                .WithMany(e => e.ProjectEmployees)
                .HasForeignKey(pe => pe.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);
            
            // ProjectEmployee unique constraint (one employee can be assigned to same project only once)
            modelBuilder.Entity<ProjectEmployee>()
                .HasIndex(pe => new { pe.ProjectId, pe.EmployeeId, pe.IsActive })
                .IsUnique();
            
            // ProjectRequest relationships
            modelBuilder.Entity<ProjectRequest>()
                .HasOne(pr => pr.Employee)
                .WithMany()
                .HasForeignKey(pr => pr.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);
            
            modelBuilder.Entity<ProjectRequest>()
                .HasOne(pr => pr.Project)
                .WithMany()
                .HasForeignKey(pr => pr.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);
            
            modelBuilder.Entity<ProjectRequest>()
                .HasOne(pr => pr.Reviewer)
                .WithMany()
                .HasForeignKey(pr => pr.ReviewedBy)
                .OnDelete(DeleteBehavior.Restrict);
            
            // CheckInOut project relationship (optional)
            modelBuilder.Entity<CheckInOut>()
                .HasOne(c => c.Project)
                .WithMany()
                .HasForeignKey(c => c.ProjectId)
                .OnDelete(DeleteBehavior.SetNull);
            
            // WorkingStatus project relationship (optional)
            modelBuilder.Entity<WorkingStatus>()
                .HasOne(ws => ws.Project)
                .WithMany()
                .HasForeignKey(ws => ws.ProjectId)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
