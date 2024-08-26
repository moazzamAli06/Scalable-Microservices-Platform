using IntegrationEventLogEF;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Notification.Persistence.Seeds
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
                var applicationDbContext = scope.ServiceProvider.GetService<NotificationDbContext>();
                applicationDbContext?.Database.Migrate();
                var integrationEventLogDbContext = scope.ServiceProvider.GetService<IntegrationEventLogContext>();
                integrationEventLogDbContext?.Database.Migrate();
                //SeedApplicationData(applicationDbContext).GetAwaiter().GetResult();

            }

        }

        //private static async Task SeedApplicationData(NotificationDbContext applicationDbContext)
        //{
        //    using var transaction = await applicationDbContext.Database.BeginTransactionAsync();
        //    try
            
        //        await transaction.CommitAsync();
        //    }
        //    catch (Exception ex)
        //    {
                
        //        await transaction.RollbackAsync();
        //        throw;
        //    }
        //}
    }
}
