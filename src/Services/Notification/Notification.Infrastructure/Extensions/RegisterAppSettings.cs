//using Notification.Application.Common.Contracts;
//using Notification.Domain.Settings;
//using Notification.Infrastructure.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Promentum.Shared.Common.Setting;
using Promentum.Shared.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Notification.Infrastructure.Extensions
{
	public static class ConfigureAppSettings
	{
		public static IServiceCollection RegisterAppSettings(this IServiceCollection serviceCollection, IConfiguration configuration)
		{
			serviceCollection.Configure<MailSettings>(configuration.GetSection("MailSettings"));
			//serviceCollection.Configure<JwtSettings>(configuration.GetSection("JwtSettings"));
			//serviceCollection.Configure<MicroServicesUrlSettings>(configuration.GetSection("MicroservicesUrl"));
			//serviceCollection.Configure<IdentityServerSettings>(configuration.GetSection("IdentityServerConfiguration"));
			//serviceCollection.Configure<WorkerServiceSettings>(configuration.GetSection("WorkerServiceSettings"));
			//serviceCollection.Configure<AzureStorageSettings>(configuration.GetSection("AzureStorageAccount"));
			//serviceCollection.Configure<GrpcServerUrlSettings>(configuration.GetSection("GrpcServerUrl"));
			//Log.Information("Grpc server urls:{@GrpcServerUrl}", configuration.GetSection("GrpcServerUrl")["UserBackendApiServer"]);
			//Log.Information("Grpc server urls:{@MicroservicesUrl}", configuration.GetSection("MicroservicesUrl")["ClientApplication"]);
			return serviceCollection;
		}
	}
}
