using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.Entities;

namespace UserManagement.Persistence
{
    public class UserManagementDbContext:DbContext
    {
        public UserManagementDbContext(DbContextOptions<UserManagementDbContext> options)
       : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Company> Companies { get; set; }
        public DbSet<CompanyService> CompanyServices { get; set; }
        public DbSet<CompanyExperty> CompanyExperties { get; set; }
        public DbSet<UserGroup> UserGroups { get; set; }
        public DbSet<UserInterest> UserInterests { get; set; }
        public DbSet<Interest> Interests { get; set; }
        public DbSet<Experty> Experties { get; set; }
        public DbSet<Service> Services { get; set; }
        public DbSet<Group> Groups { get; set; }
        public DbSet<BusinessPartnerRequest> BusinessPartnerRequests { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<UserGroup>()
                .HasKey(us => new { us.UserId, us.GroupId });

            modelBuilder.Entity<UserGroup>()
                .HasOne(us => us.User)
                .WithMany(u => u.UserGroups)
                .HasForeignKey(us => us.UserId);

            modelBuilder.Entity<UserGroup>()
                .HasOne(us => us.Group)
                .WithMany(p => p.UserGroups)
                .HasForeignKey(us => us.GroupId);

            modelBuilder.Entity<UserInterest>()
               .HasKey(us => new { us.UserId, us.InterestId });

            modelBuilder.Entity<UserInterest>()
                .HasOne(us => us.User)
                .WithMany(u => u.UserInterests)
                .HasForeignKey(us => us.UserId);

            modelBuilder.Entity<UserInterest>()
                .HasOne(us => us.Interest)
                .WithMany(p => p.UserInterests)
                .HasForeignKey(us => us.InterestId);

            modelBuilder.Entity<CompanyExperty>()
              .HasKey(us => new { us.CompanyId, us.ExpertyId });

            modelBuilder.Entity<CompanyExperty>()
                .HasOne(us => us.Company)
                .WithMany(u => u.CompanyExperties)
                .HasForeignKey(us => us.CompanyId);

            modelBuilder.Entity<CompanyExperty>()
                .HasOne(us => us.Experty)
                .WithMany(p => p.CompanyExperties)
                .HasForeignKey(us => us.ExpertyId);

            modelBuilder.Entity<CompanyService>()
             .HasKey(us => new { us.CompanyId, us.ServiceId });

            modelBuilder.Entity<CompanyService>()
               .HasOne(us => us.Company)
               .WithMany(p => p.CompanyServices)
               .HasForeignKey(us => us.CompanyId);

            modelBuilder.Entity<CompanyService>()
               .HasOne(us => us.Service)
               .WithMany(p => p.CompanyServices)
               .HasForeignKey(us => us.ServiceId);

            base.OnModelCreating(modelBuilder);
        }
    }
}
