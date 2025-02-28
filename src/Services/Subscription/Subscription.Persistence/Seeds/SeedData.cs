using IntegrationEventLogEF;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Subscription.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Subscription.Persistence.Seeds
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
                var applicationDbContext = scope.ServiceProvider.GetService<SubscriptionDbContext>();
                applicationDbContext?.Database.Migrate();
                var integrationEventLogDbContext = scope.ServiceProvider.GetService<IntegrationEventLogContext>();
                integrationEventLogDbContext?.Database.Migrate();
                var rolesAndPermissions = Promentum.Shared.Settings.Permission.GetRoles();
                if (rolesAndPermissions.Any())
                {
                    var roles = rolesAndPermissions.Select(x => x.Key).ToList();
                    SeedApplicationData(applicationDbContext, roles ?? new List<string>()).GetAwaiter().GetResult();
                }

            }

        }

        private static async Task SeedApplicationData(SubscriptionDbContext applicationDbContext, List<string> roles)
        {
            using var transaction = await applicationDbContext.Database.BeginTransactionAsync();
            try
            {
                if (roles.Any())
                {
                    foreach (var item in roles)
                    {
                        if (!await applicationDbContext.SubscriptionPlans.AnyAsync(x => x.Name == item))
                        {
                            await applicationDbContext.SubscriptionPlans.AddAsync(new SubscriptionPlan
                            {
                                Name = item,
                                Description = string.Empty,
                                CreatedOn = DateTimeOffset.UtcNow,
                                Price = 0,
                                DurationInDays = 30,
                                IsDeleted = false
                            });
                            await applicationDbContext.SaveChangesAsync();
                        }

                    }
                    //await applicationDbContext.SaveChangesAsync();
                    await transaction.CommitAsync();

                }
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                throw;
               
            }
        }
    }
}
