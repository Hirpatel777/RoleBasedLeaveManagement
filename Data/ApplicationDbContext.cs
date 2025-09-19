using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using RoleBasedLeaveManagement.Models;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace RoleBasedLeaveManagement.Data
{
    public class ApplicationDbContext : IdentityDbContext<User>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
        {
        }

        public DbSet<LeaveRequest> LeaveRequests { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Configure relationships
            builder.Entity<User>()
                .HasMany(u => u.TeamMembers)
                .WithOne(u => u.Manager)
                .HasForeignKey(u => u.ManagerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<LeaveRequest>()
                .HasOne(lr => lr.User)
                .WithMany(u => u.LeaveRequests)
                .HasForeignKey(lr => lr.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            //builder.Entity<LeaveRequest>()
            //    .HasOne(lr => lr.ReviewedBy)
            //    .WithMany()
            //    .HasForeignKey(lr => lr.ReviewedById)
            //    .OnDelete(DeleteBehavior.Restrict);

        }
    }
}
