using CelebrationPortal.API.Models;
using Microsoft.EntityFrameworkCore;

namespace CelebrationPortal.API.Data
{
    public class CelebrationDbContext : DbContext
    {
        public CelebrationDbContext(DbContextOptions<CelebrationDbContext> options) : base(options) { }

        // DbSets
        public DbSet<Employee> Employees { get; set; }
        public DbSet<EmployeeDetails> EmployeeDetails { get; set; }
        public DbSet<Wish> Wishes { get; set; }
        public DbSet<Reply> Replies { get; set; }
        public DbSet<LoginLog> LoginLogs { get; set; }
        public DbSet<UserActivity> UserActivities { get; set; }
        public DbSet<GreetingTemplate> GreetingTemplates { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Admin> Admins { get; set; }
        public DbSet<HrAdmin> HrAdmins { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Employee → EmployeeDetails (1-to-many)
            modelBuilder.Entity<EmployeeDetails>()
                .HasOne(ed => ed.Employee)
                .WithMany(e => e.EmployeeDetails)
                .HasForeignKey(ed => ed.EmpId)
                .OnDelete(DeleteBehavior.Cascade);

            // Greeting Templates Seed
            modelBuilder.Entity<GreetingTemplate>().HasData(
                new GreetingTemplate { Id = 1, Title = "Birthday", Content = "🎉 Happy Birthday {Name}! 🎂 Wishing you a wonderful year ahead." },
                new GreetingTemplate { Id = 2, Title = "Anniversary", Content = "🎊 Happy Work Anniversary {Name}! 🎉 Thank you for your contributions." }
            );

            // Roles Seed
            modelBuilder.Entity<Role>().HasData(
                new Role { RoleId = 1, RoleName = "Admin" },
                new Role { RoleId = 2, RoleName = "HR" },
                new Role { RoleId = 3, RoleName = "Employee" }
            );

            // Admin Seed
            modelBuilder.Entity<Admin>().HasData(
                new Admin
                {
                    AdminID = 1,
                    Name = "admin",
                    Email = "admin@portal.com",
                    PasswordHash = "admin123", 
                    RoleID = 1
                }
            );

            // HR Admin Seed
            modelBuilder.Entity<HrAdmin>().HasData(
                new HrAdmin
                {
                    HRAdminID = 1,
                    Name = "hradmin",
                    Email = "hr@portal.com",
                    PasswordHash = "hr123", 
                    RoleID = 2
                }
            );

            // Setup Foreign Keys
            modelBuilder.Entity<Admin>()
                .HasOne<Role>()
                .WithMany()
                .HasForeignKey(a => a.RoleID);

            modelBuilder.Entity<HrAdmin>()
                .HasOne<Role>()
                .WithMany()
                .HasForeignKey(h => h.RoleID);
        }
    }
}
