using IntegrationEventLogEF;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using UserManagement.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Infrastructure.Extensions
{
	public static class DatabaseConfiguration
	{
		public static IServiceCollection ConfigureDatabase(this IServiceCollection services,
			IConfiguration configuration)
		{
			var connectionString = configuration.GetSection("ConnectionString").Value;

			//Console.WriteLine($"Database Config: {connectionString}");
			// Configuring identity Db context
			services.AddDbContext<UserManagementDbContext>(options =>
				options.UseNpgsql(connectionString, sql => sql.MigrationsAssembly(typeof(UserManagementDbContext).Assembly.FullName))
				);

            services.AddDbContext<IntegrationEventLogContext>(options => {
                options.UseNpgsql(connectionString, // Ensure this matches your configuration
                    npgsqlOptionsAction: sqlOptions => {
                        sqlOptions.MigrationsAssembly(typeof(UserManagementDbContext).Assembly.FullName); // Ensure this is the correct assembly
                        sqlOptions.EnableRetryOnFailure(
                            maxRetryCount: 15,
                            maxRetryDelay: TimeSpan.FromSeconds(30),
                            errorCodesToAdd: null); // Connection resiliency
                    });
            });
            return services;
		}
	}
}
