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
        public DbSet<CompanyIndustry> CompanyIndustries { get; set; }
        public DbSet<CompanyService> CompanyServices { get; set; }
        public DbSet<UserGroup> UserGroups { get; set; }
        public DbSet<UserInterest> UserInterests { get; set; }
        public DbSet<CompanyClaimRequest> CompanyClaimRequests { get; set; }
        public DbSet<CompanyJoinRequest> CompanyJoinRequests { get; set; }
        public DbSet<Interest> Interests { get; set; }
        public DbSet<Industry> Industry { get; set; }
        public DbSet<Service> Services { get; set; }
        public DbSet<Group> Groups { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<CompanyCategory> CompanyCategories { get; set; }
        public DbSet<AssociatedUser> AssociatedUsers { get; set; }
        public DbSet<CompanyFavourite> CompanyFavourites { get; set; }
        public DbSet<BroadcastMessage> BroadcastMessages { get; set; }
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

            ///////////////////
            modelBuilder.Entity<CompanyCategory>()
                .HasKey(cc => new { cc.CompanyId, cc.CategoryId });

            modelBuilder.Entity<CompanyCategory>()
                .HasOne(cc => cc.Category)
                .WithMany(u => u.CompanyCategories)
                .HasForeignKey(cc => cc.CategoryId);

            modelBuilder.Entity<CompanyCategory>()
                .HasOne(cc => cc.Company)
                .WithMany(p => p.CompanyCategories)
                .HasForeignKey(cc => cc.CompanyId);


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

            modelBuilder.Entity<CompanyIndustry>()
              .HasKey(us => new { us.CompanyId, us.IndustryId });

            modelBuilder.Entity<CompanyIndustry>()
                .HasOne(us => us.Company)
                .WithMany(u => u.CompanyIndustries)
                .HasForeignKey(us => us.CompanyId);

            modelBuilder.Entity<CompanyIndustry>()
                .HasOne(us => us.Industry)
                .WithMany(p => p.CompanyIndustries)
                .HasForeignKey(us => us.IndustryId);

            modelBuilder.Entity<CompanyService>()
             .HasKey(us => new { us.CompanyId, us.ServiceId, us.IndustryId });

            //modelBuilder.Entity<CompanyService>()
            //   .HasOne(us => us.Company)
            //   .WithMany(p => p.CompanyServices)
            //   .HasForeignKey(us => us.CompanyId);

            modelBuilder.Entity<CompanyService>()
               .HasOne(us => us.Service)
               .WithMany(p => p.CompanyServices)
               .HasForeignKey(us => us.ServiceId);

            modelBuilder.Entity<CompanyClaimRequest>()
               .HasKey(us => new { us.CompanyId, us.RequestUserId });

            modelBuilder.Entity<CompanyClaimRequest>()
                .HasOne(us => us.User)
                .WithMany(u => u.ClaimRequests)
                .HasForeignKey(us => us.RequestUserId);

            modelBuilder.Entity<CompanyClaimRequest>()
                .HasOne(us => us.Company)
                .WithMany(p => p.ClaimRequests)
                .HasForeignKey(us => us.CompanyId);


            modelBuilder.Entity<CompanyJoinRequest>()
               .HasKey(us => new { us.CompanyId, us.RequestUserId });

            modelBuilder.Entity<CompanyJoinRequest>()
                .HasOne(us => us.User)
                .WithMany(u => u.JoinRequests)
                .HasForeignKey(us => us.RequestUserId);

            modelBuilder.Entity<CompanyJoinRequest>()
                .HasOne(us => us.Company)
                .WithMany(p => p.JoinRequests)
                .HasForeignKey(us => us.CompanyId);


            modelBuilder.Entity<CompanyFavourite>()
               .HasKey(us => new { us.CompanyId, us.UserId });

            modelBuilder.Entity<CompanyFavourite>()
                .HasOne(us => us.User)
                .WithMany(u => u.CompanyFavourites)
                .HasForeignKey(us => us.UserId);

            modelBuilder.Entity<CompanyFavourite>()
                .HasOne(us => us.Company)
                .WithMany(p => p.CompanyFavourites)
                .HasForeignKey(us => us.CompanyId);

            base.OnModelCreating(modelBuilder);
        }
    }
}
