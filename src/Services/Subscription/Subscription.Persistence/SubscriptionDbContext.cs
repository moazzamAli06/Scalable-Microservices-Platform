using Microsoft.EntityFrameworkCore;
using Subscription.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Subscription.Persistence
{
	public class SubscriptionDbContext : DbContext
	{
		public SubscriptionDbContext(DbContextOptions<SubscriptionDbContext> options)
	   : base(options)
		{
		}

		public DbSet<ApplicationUser> Users { get; set; }
		public DbSet<SubscriptionPlan> SubscriptionPlans { get; set; }
		public DbSet<UserSubscription> UserSubscriptions { get; set; }
		public DbSet<Invoice> Invoices { get; set; }

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
            modelBuilder.Entity<UserSubscription>()
        .HasKey(us => new { us.UserId, us.PlanId });

            modelBuilder.Entity<UserSubscription>()
                .HasOne(us => us.User)
                .WithMany(u => u.UserSubscriptions)
                .HasForeignKey(us => us.UserId);

            modelBuilder.Entity<UserSubscription>()
                .HasOne(us => us.SubscriptionPlan)
                .WithMany(p => p.UserSubscriptions)
                .HasForeignKey(us => us.PlanId);

            base.OnModelCreating(modelBuilder);
        }
	}
}
