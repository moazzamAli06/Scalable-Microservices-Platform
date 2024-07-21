using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Subscription.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Subscription.Infrastructure.Extensions
{
	public static class DatabaseConfiguration
	{
		public static IServiceCollection ConfigureDatabase(this IServiceCollection services,
			IConfiguration configuration)
		{
			var connectionString = configuration.GetSection("ConnectionString").Value;

			// Configuring identity Db context
			services.AddDbContext<SubscriptionDbContext>(options =>
				options.UseNpgsql(connectionString, sql => sql.MigrationsAssembly(typeof(SubscriptionDbContext).Assembly.FullName))
				);
			return services;
		}
	}
}
