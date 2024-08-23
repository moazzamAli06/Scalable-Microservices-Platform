using IntegrationEventLogEF;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Persistence.Seeds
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
                var applicationDbContext = scope.ServiceProvider.GetService<UserManagementDbContext>();
                applicationDbContext?.Database.Migrate();
                var integrationEventLogDbContext = scope.ServiceProvider.GetService<IntegrationEventLogContext>();
                integrationEventLogDbContext?.Database.Migrate();
                SeedApplicationData(applicationDbContext).GetAwaiter().GetResult();

            }

        }

        private static async Task SeedApplicationData(UserManagementDbContext applicationDbContext)
        {
            using var transaction = await applicationDbContext.Database.BeginTransactionAsync();
            try
            {
                if (!applicationDbContext.Services.Any())
                {
                    await applicationDbContext.Services.AddRangeAsync(new Domain.Entities.Service[]
                    {
                        new Domain.Entities.Service
                        {
                            Title = "Mobile Development",
                            IsActive = true
                        },
                        new Domain.Entities.Service
                        {
                            Title = "ERP Training and Support",
                            IsActive = true
                        },
                         new Domain.Entities.Service
                        {
                            Title = "Software Maintenance and Support",
                            IsActive = true
                        },
                          new Domain.Entities.Service
                        {
                            Title = "Security Audits and Compliance",
                            IsActive = true
                        },
                           new Domain.Entities.Service
                        {
                            Title = "Help Desk Support",
                            IsActive = true
                        }
                    });
                    await applicationDbContext.SaveChangesAsync();


                }
                if (!applicationDbContext.Experties.Any())
                {
                    await applicationDbContext.Experties.AddRangeAsync(new Domain.Entities.Experty[]
                    {
                        new Domain.Entities.Experty
                        {
                            Title = "Enterprise Application Development",
                            IsActive = true
                        },
                        new Domain.Entities.Experty
                        {
                            Title = "Web Development",
                            IsActive = true
                        },
                         new Domain.Entities.Experty
                        {
                            Title = "Software Maintenance and Support",
                            IsActive = true
                        },
                          new Domain.Entities.Experty
                        {
                            Title = "IT Infrastructure Assessment",
                            IsActive = true
                        },
                           new Domain.Entities.Experty
                        {
                            Title = "Design",
                            IsActive = true
                        }
                    });
                    await applicationDbContext.SaveChangesAsync();

                }
                if (!applicationDbContext.Interests.Any())
                {
                    await applicationDbContext.Interests.AddRangeAsync(new Domain.Entities.Interest[]
                    {
                        new Domain.Entities.Interest
                        {
                            Title = "Software Development",
                            IsActive = true
                        },
                        new Domain.Entities.Interest
                        {
                            Title = "Cybersecurity",
                            IsActive = true
                        },
                         new Domain.Entities.Interest
                        {
                            Title = "Internet of things (IOT)",
                            IsActive = true
                        },
                          new Domain.Entities.Interest
                        {
                            Title = "AI and Machine Learning",
                            IsActive = true
                        },
                           new Domain.Entities.Interest
                        {
                            Title = "Blockchain and Cryptocurrency",
                            IsActive = true
                        }
                    });
                    await applicationDbContext.SaveChangesAsync();

                }

                if (!applicationDbContext.Groups.Any())
                {
                    await applicationDbContext.Groups.AddRangeAsync(new Domain.Entities.Group[]
                    {
                        new Domain.Entities.Group
                        {
                            Name = "Promentum",
                            IsActive = true
                        },
                        new Domain.Entities.Group
                        {
                            Name = "Admin",
                            IsActive = true
                        },
                         new Domain.Entities.Group
                        {
                            Name = "Entrepreneur-free",
                            IsActive = true
                        },
                          new Domain.Entities.Group
                        {
                            Name = "Entrepreneur-Essential",
                            IsActive = true
                        },
                           new Domain.Entities.Group
                        {
                            Name = "Entrepreneur-Advanced",
                            IsActive = true
                        }
                           ,
                           new Domain.Entities.Group
                        {
                            Name = "Investor",
                            IsActive = true
                        }
                           ,
                           new Domain.Entities.Group
                        {
                            Name = "Advisor",
                            IsActive = true
                        }
                           ,
                           new Domain.Entities.Group
                        {
                            Name = "BusinessPartner",
                            IsActive = true
                        }

                    });
                    await applicationDbContext.SaveChangesAsync();

                }
                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                
                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}
