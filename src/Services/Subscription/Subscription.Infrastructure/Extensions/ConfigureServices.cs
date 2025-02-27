using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Promentum.Shared.Common.Contract;
using Promentum.Shared.utility;
using Subscription.Application.Common.Contracts;
using Subscription.Infrastructure.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Subscription.Infrastructure.Extensions
{
	public static class ConfigureServices
	{
		public static IServiceCollection ConfigureService(this IServiceCollection services)
		{
			services.AddScoped<IUserSubscriptionService, UserSubscriptionService>();
			services.AddScoped<ISubscriptionPlanService, SubscriptionPlanService>();
			//services.AddScoped<IUserService, UserService>();
			//services.AddScoped<ICacheManagerService, CacheManagerService>();
			//services.AddScoped<IStorageManagerService, StorageManagerService>();

			//Need to take a look
			//services.AddHostedService<UserDeletionWorkerService>();
		
			return services;
		}
	}
}
