using Identity.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace Identity.Persistence
{
	public class ApplicationDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, Guid, IdentityUserClaim<Guid>, ApplicationUserRole, IdentityUserLogin<Guid>, IdentityRoleClaim<Guid>, IdentityUserToken<Guid>>
	{
		private DbSet<ApplicationRole> Roles { get; set; }
		private DbSet<ApplicationUserRole> UserRoles { get; set; }
		public DbSet<ApplicationRefreshToken> RefreshTokens { get; set; }
		public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
		: base(options)
		{
		}

		protected override void OnModelCreating(ModelBuilder builder)
		{
			base.OnModelCreating(builder);

			// Define the composite key for ApplicationUserRole
			builder.Entity<ApplicationUserRole>()
				.HasKey(ur => new { ur.UserId, ur.RoleId });

			// Configure the relationships
			builder.Entity<ApplicationUserRole>()
				.HasOne(ur => ur.User)
				.WithMany(u => u.UserRoles)
				.HasForeignKey(ur => ur.UserId);

			builder.Entity<ApplicationUserRole>()
				.HasOne(ur => ur.Role)
				.WithMany(r => r.UserRoles)
				.HasForeignKey(ur => ur.RoleId);

			builder.Entity<ApplicationRole>().HasData(
				 new ApplicationRole {Id = new Guid("fc41fad7-6f48-4dbb-b976-489337f2d54c"), Name = "Promentum", NormalizedName = "PROMENTUM" },
		   new ApplicationRole { Id = new Guid("f16eb0fc-b6eb-4649-826d-63b6f8c0762c"), Name = "Admin", NormalizedName = "ADMIN" },
		   new ApplicationRole { Id = new Guid("9f966209-33e7-4f7b-9abe-3fa46cf3c57a"), Name = "User", NormalizedName = "USER" });

			// Apply OpenIddict models
			builder.UseOpenIddict<Guid>();
		}
	}
}
