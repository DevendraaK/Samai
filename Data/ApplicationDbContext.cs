using Microsoft.EntityFrameworkCore;
using Samai.Controllers;
using Samai.Models;

namespace Samai.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<Attendance> Attendances { get; set; }
        public DbSet<LeaveRequest> LeaveRequests { get; set; }
        public DbSet<LeaveTable> LeaveTables { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<CTC> CTCS { get; set; }
        public DbSet<AttedanceJob> AttedanceJobs { get; set; }

        public DbSet<SystemConfigurations> SystemConfigurations { get; set; }

        public DbSet<Holiday> Holidays { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configure LeaveRequest relationships
            modelBuilder.Entity<LeaveRequest>()
                .HasOne(lr => lr.Employee)
                .WithMany(e => e.LeaveRequests)
                .HasForeignKey(lr => lr.EmployeeId)
                .OnDelete(DeleteBehavior.ClientCascade); // Changed from Cascade

            //modelBuilder.Entity<LeaveRequest>()
            //    .HasOne(lr => lr.Manager) // Keep your existing Manager navigation
            //    .WithMany()
            //    .HasForeignKey(lr => lr.ManagerId)
            //    .OnDelete(DeleteBehavior.Restrict); // Changed from Cascade

            // Employee self-reference
            modelBuilder.Entity<Employee>()
                .HasMany(e => e.TeamMembers)
                .WithOne(e => e.Manager)
                .HasForeignKey(e => e.ManagerId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}