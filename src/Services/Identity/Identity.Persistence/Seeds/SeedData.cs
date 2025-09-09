using Identity.Domain.Entities;
using IntegrationEventLogEF;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Identity.Persistence.Seeds
{
	public static class SeedData
	{
        public static void CheckAndSeedData(this IServiceCollection services, bool isStartedWithMain = false)
        {
            if (!isStartedWithMain)
            {
                return;
            }

            var serviceProvider = services.BuildServiceProvider();

            using (var scope = serviceProvider.GetRequiredService<IServiceScopeFactory>().CreateScope())
            {
                
                // Migrating application db context and seeding configuration data
                var applicationDbContext = scope.ServiceProvider.GetService<ApplicationDbContext>();
                //Console.WriteLine($"Database config: {applicationDbContext.Database.GetConnectionString()}");
                applicationDbContext?.Database.Migrate();
                var integrationEventLogDbContext = scope.ServiceProvider.GetService<IntegrationEventLogContext>();
                integrationEventLogDbContext?.Database.Migrate();
                var userManager = scope.ServiceProvider.GetService<UserManager<ApplicationUser>>();
                var roleManager = scope.ServiceProvider.GetService<RoleManager<ApplicationRole>>();
                SeedApplicationData(userManager, roleManager).GetAwaiter().GetResult();
            }

        }

        private static async Task SeedApplicationData(UserManager<ApplicationUser> userManager, RoleManager<ApplicationRole> roleManager)
        {
            // Seeding Roles
            if (!await roleManager.RoleExistsAsync(UserRoles.SuperAdmin))
            {
                await roleManager.CreateAsync(new ApplicationRole()
                {
                    Name = UserRoles.SuperAdmin
                });
            }
            if (!await roleManager.RoleExistsAsync(UserRoles.GlobalAdmin))
            {
                await roleManager.CreateAsync(new ApplicationRole()
                {
                    Name = UserRoles.GlobalAdmin
                });
            }

            if (!await roleManager.RoleExistsAsync(UserRoles.EntrepreneurFree))
            {
                await roleManager.CreateAsync(new ApplicationRole()
                {
                    Name = UserRoles.EntrepreneurFree
                });
            }

            if (!await roleManager.RoleExistsAsync(UserRoles.EntrepreneurEssential))
            {
                await roleManager.CreateAsync(new ApplicationRole()
                {
                    Name = UserRoles.EntrepreneurEssential
                });
            }

            if (!await roleManager.RoleExistsAsync(UserRoles.EntrepreneurAdvanced))
            {
                await roleManager.CreateAsync(new ApplicationRole()
                {
                    Name = UserRoles.EntrepreneurAdvanced
                });
            }

            if (!await roleManager.RoleExistsAsync(UserRoles.EntrepreneurExtensive))
            {
                await roleManager.CreateAsync(new ApplicationRole()
                {
                    Name = UserRoles.EntrepreneurExtensive
                });
            }

            if (!await roleManager.RoleExistsAsync(UserRoles.Investor))
            {
                await roleManager.CreateAsync(new ApplicationRole()
                {
                    Name = UserRoles.Investor
                });
            }

            if (!await roleManager.RoleExistsAsync(UserRoles.Advisor))
            {
                await roleManager.CreateAsync(new ApplicationRole()
                {
                    Name = UserRoles.Advisor
                });
            }

            if (!await roleManager.RoleExistsAsync(UserRoles.BusinessPartner))
            {
                await roleManager.CreateAsync(new ApplicationRole()
                {
                    Name = UserRoles.BusinessPartner
                });
            }
            // Seeding super admin
            //var result = await userManager.FindByNameAsync("promentum@yopmail.com");
            //if (result == null)
            //{
            //    var superAdmin = new ApplicationUser()
            //    {
            //        Id = Guid.NewGuid(),
            //        UserName = "promentum",
            //        Name = "promentum",
            //        Email = "promentum@yopmail.com",
            //        LockoutEnabled = false,
            //        PhoneNumber = "12345678",
            //        EmailConfirmed = true,
            //        CreateAt = DateTime.UtcNow,
            //        ModifiedAt  = DateTime.UtcNow,
            //        IsActive = true
            //    };

            //    var isUserCreated = await userManager.CreateAsync(superAdmin, "Pa$$w0rd");
            //    await userManager.AddToRoleAsync(superAdmin, UserRoles.SuperAdmin);
            //}
        }

    }
}
