using IntegrationEventLogEF;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.Entities;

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
                if (!await applicationDbContext.Industry.AnyAsync())
                {
                    var jsonFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "IndustryAndServiceRelated.json");

                    if (!File.Exists(jsonFilePath))
                        throw new FileNotFoundException("IndustryAndServiceRelated file not found.");

                    var jsonContent = File.ReadAllText(jsonFilePath);
                    // Deserialize JSON into C# objects
                    var Industry = JsonConvert.DeserializeObject<List<IndustryObj>>(jsonContent);

                    // Accessing the JSON data
                    foreach (var industry in Industry)
                    {
                        var newIndustry = new Industry { Title = industry.Label, IsActive = true, IsDeleted = false };
                        await applicationDbContext.Industry.AddAsync(newIndustry);
                        var response = await applicationDbContext.SaveChangesAsync();
                        foreach (var service in industry.Services)
                        {
                            await applicationDbContext.Services.AddAsync(new Service { IndustryId = newIndustry.Id, Title = service.Value, IsActive = true, IsDeleted = false });
                            await applicationDbContext.SaveChangesAsync();
                        }
                    }

                }
                if (!await applicationDbContext.Interests.AnyAsync())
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
                if (!await applicationDbContext.Groups.AnyAsync())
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
                if (!await applicationDbContext.Categories.AnyAsync())
                {
                    await applicationDbContext.Categories.AddRangeAsync(new Domain.Entities.Category[]
                    {
                        new Domain.Entities.Category
                        {
                            Name = "Crowdfunding",
                            IsActive = true
                        },
                        new Domain.Entities.Category
                        {
                            Name = "BA Networks",
                            IsActive = true
                        },
                         new Domain.Entities.Category
                        {
                            Name = "Science-Technology and Dev Parks",
                            IsActive = true
                        },
                          new Domain.Entities.Category
                        {
                            Name = "Startup Communities - Media and Resources",
                            IsActive = true
                        },
                           new Domain.Entities.Category
                        {
                            Name = "Student Enterpreneurship",
                            IsActive = true
                        }
                           ,
                           new Domain.Entities.Category
                        {
                            Name = "Universities",
                            IsActive = true
                        }
                           ,
                           new Domain.Entities.Category
                        {
                            Name = "Local Entry Points",
                            IsActive = true
                        }
                           ,
                           new Domain.Entities.Category
                        {
                            Name = "Regional Entry Points",
                            IsActive = true
                        },
                           new Domain.Entities.Category
                        {
                            Name = "GTS Institutes",
                            IsActive = true
                        },
                           new Domain.Entities.Category
                        {
                            Name = "Coworking Spaces",
                            IsActive = true
                        },
                           new Domain.Entities.Category
                        {
                            Name = "National Clusters",
                            IsActive = true
                        },
                           new Domain.Entities.Category
                        {
                            Name = "Other Clusters",
                            IsActive = true
                        },
                           new Domain.Entities.Category
                        {
                            Name = "Miscellaneous",
                            IsActive = true
                        },
                           new Domain.Entities.Category
                        {
                            Name = "Events-Awards & Competitions",
                            IsActive = true
                        },
                           new Domain.Entities.Category
                        {
                            Name = "Female Initiatives",
                            IsActive = true
                        },
                           new Domain.Entities.Category
                        {
                            Name = "Softfunding",
                            IsActive = true
                        },
                           new Domain.Entities.Category
                        {
                            Name = "Corporates in Ecosystem",
                            IsActive = true
                        },
                           new Domain.Entities.Category
                        {
                            Name = "Later Stage Capitol",
                            IsActive = true
                        },
                           new Domain.Entities.Category
                        {
                            Name = "Seed and Venture Capitol",
                            IsActive = true
                        },
                           new Domain.Entities.Category
                        {
                            Name = "Incubators and Accelerators",
                            IsActive = true
                        },
                           new Domain.Entities.Category
                        {
                            Name = "Corporates in Ecosystem",
                            IsActive = true
                        }
                    });
                    await applicationDbContext.SaveChangesAsync();

                }
                //if (!await applicationDbContext.Industry.AnyAsync())
                //{
                //    await applicationDbContext.Industry.AddRangeAsync(new Domain.Entities.Industry[]
                //    {
                //        new Domain.Entities.Industry
                //        {
                //            Title = "Operations",
                //            IsActive = true,
                //            IsDeleted = false
                //        },
                //        new Domain.Entities.Industry
                //        {
                //            Title = "Finance and Insurance",
                //            IsActive = true,
                //            IsDeleted = false
                //        },
                //        new Domain.Entities.Industry
                //        {
                //            Title = "E-commerce and Retail",
                //            IsActive = true,
                //            IsDeleted = false
                //        },
                //        new Domain.Entities.Industry
                //        {
                //            Title = "Logistics and Transportation",
                //            IsActive = true,
                //            IsDeleted = false
                //        },
                //        new Domain.Entities.Industry
                //        {
                //            Title = "Education and Training",
                //            IsActive = true,
                //            IsDeleted = false
                //        },
                //        new Domain.Entities.Industry
                //        {
                //            Title = "Legal",
                //            IsActive = true,
                //            IsDeleted = false
                //        },
                //        new Domain.Entities.Industry
                //        {
                //            Title = "Real Estate and Property Management",
                //            IsActive = true,
                //            IsDeleted = false
                //        },
                //        new Domain.Entities.Industry
                //        {
                //            Title = "Marketing and Advertising",
                //            IsActive = true,
                //            IsDeleted = false
                //        },
                //        new Domain.Entities.Industry
                //        {
                //            Title = "Health and Wellness",
                //            IsActive = true,
                //            IsDeleted = false
                //        },
                //        new Domain.Entities.Industry
                //        {
                //            Title = "Technology and Software",
                //            IsActive = true,
                //            IsDeleted = false
                //        },
                //        new Domain.Entities.Industry
                //        {
                //            Title = "Grants",
                //            IsActive = true,
                //            IsDeleted = false
                //        },
                //        new Domain.Entities.Industry
                //        {
                //            Title = "CleanTech",
                //            IsActive = true,
                //            IsDeleted = false
                //        },
                //        new Domain.Entities.Industry
                //        {
                //            Title = "Biotech",
                //            IsActive = true,
                //            IsDeleted = false
                //        },
                //        new Domain.Entities.Industry
                //        {
                //            Title = "Growth Capital",
                //            IsActive = true,
                //            IsDeleted = false
                //        },
                //        new Domain.Entities.Industry
                //        {
                //            Title = "Seed Funding",
                //            IsActive = true,
                //            IsDeleted = false
                //        },
                //        new Domain.Entities.Industry
                //        {
                //            Title = "Startup Support",
                //            IsActive = true,
                //            IsDeleted = false
                //        },
                //        new Domain.Entities.Industry
                //        {
                //            Title = "EdTech",
                //            IsActive = true,
                //            IsDeleted = false
                //        },
                //        new Domain.Entities.Industry
                //        {
                //            Title = "Alternative Finance",
                //            IsActive = true,
                //            IsDeleted = false
                //        },
                //        new Domain.Entities.Industry
                //        {
                //            Title = "Strategic Partners",
                //            IsActive = true,
                //            IsDeleted = false
                //        },
                //        new Domain.Entities.Industry
                //        {
                //            Title = "Other",
                //            IsActive = true,
                //            IsDeleted = false
                //        },

                //    });
                //    await applicationDbContext.SaveChangesAsync();

                //}
                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                
                await transaction.RollbackAsync();
                throw;
            }
        }
    }
    internal class ServiceObj
    {
        public string Label { get; set; }
        public string Value { get; set; }
    }

    internal class IndustryObj
    {
        public string Label { get; set; }
        public List<ServiceObj> Services { get; set; }
    }

}
