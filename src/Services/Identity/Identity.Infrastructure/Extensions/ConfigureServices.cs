using Identity.Application.Common.Contracts;
using Identity.Application.Common.Handlers;
using Identity.Infrastructure.Services;
using Identity.Persistence.Seeds;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Identity.Infrastructure.Extensions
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
			services.AddScoped<IUserService, UserService>();
			services.AddScoped<JwtHandlerService>();
		
			services.AddScoped<IAuthorization, AuthorizationService>();
			services.AddTransient<SeedData>();
			return services;
		}
	}
}
