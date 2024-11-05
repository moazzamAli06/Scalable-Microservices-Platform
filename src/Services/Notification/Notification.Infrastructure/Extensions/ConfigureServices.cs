
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Notification.Application.Common.Contracts;
using Notification.Infrastructure.Services;
using Promentum.Shared.Common.Contract;
using Promentum.Shared.utility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Infrastructure.Services;

namespace Notification.Infrastructure.Extensions
{
	public static class ConfigureServices
	{
		public static IServiceCollection ConfigureService(this IServiceCollection services)
		{
			services.AddScoped<IMailManagerService, SendGridService>();
			services.AddScoped<IUserService, UserService>();
			services.AddScoped<INotificationService, NotificationService>();

			return services;
		}
	}
}
