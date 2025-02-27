
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Network.Application.Common.Contracts;
using Network.Infrastructure.IntegrationEvents;
using Network.Infrastructure.Services;
using Promentum.Shared.Common.Contract;
using Promentum.Shared.utility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Network.Infrastructure.Extensions
{
	public static class ConfigureServices
	{
		public static IServiceCollection ConfigureService(this IServiceCollection services)
		{
			services.AddScoped<IMailManagerService, SmtpService>();
			services.AddScoped<IConnectService, ConnectService>();
			services.AddScoped<IInvitationRequestService, InvitationRequestService>();
			services.AddScoped<IUserService, UserService>();
			services.AddScoped<INetworkIntegrationEventService, NetworkIntegrationEventService>();
			services.AddScoped<NetworkService>();
			services.AddScoped<IMessageService, MessageService>();
			services.AddScoped<IAdvisorService, UserService>();

			return services;
		}
	}
}
