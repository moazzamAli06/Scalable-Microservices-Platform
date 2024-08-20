using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Infrastructure.Extensions
{
	public static class ConfigureServices
	{
		public static IServiceCollection ConfigureService(this IServiceCollection services)
		{
			//services.AddScoped<IMailManagerService, SmtpService>();
			//services.AddScoped<IUserService, UserService>();
			//services.AddScoped<ICacheManagerService, CacheManagerService>();
			//services.AddScoped<IStorageManagerService, StorageManagerService>();

			//Need to take a look
			//services.AddHostedService<UserDeletionWorkerService>();
		
			return services;
		}
	}
}
