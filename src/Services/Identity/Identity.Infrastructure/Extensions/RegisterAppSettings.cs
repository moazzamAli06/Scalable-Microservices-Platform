using Identity.Application.Common.Contracts;
using Identity.Domain.Settings;
using Identity.Infrastructure.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Promentum.Shared.Settings;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Identity.Infrastructure.Extensions
{
	public static class ConfigureAppSettings
	{
		public static IServiceCollection RegisterAppSettings(this IServiceCollection serviceCollection, IConfiguration configuration)
		{
			serviceCollection.Configure<ApplicationUrlSettings>(configuration.GetSection("MicroservicesUrl"));
			serviceCollection.Configure<JwtSettings>(configuration.GetSection("JwtSettings"));
			//serviceCollection.Configure<MicroServicesUrlSettings>(configuration.GetSection("MicroservicesUrl"));
			//serviceCollection.Configure<IdentityServerSettings>(configuration.GetSection("IdentityServerConfiguration"));
			//serviceCollection.Configure<WorkerServiceSettings>(configuration.GetSection("WorkerServiceSettings"));
			//serviceCollection.Configure<AzureStorageSettings>(configuration.GetSection("AzureStorageAccount"));
			//serviceCollection.Configure<GrpcServerUrlSettings>(configuration.GetSection("GrpcServerUrl"));
			//Log.Information("Grpc server urls:{@GrpcServerUrl}", configuration.GetSection("GrpcServerUrl")["UserBackendApiServer"]);
			//Log.Information("Event bus:{@EventBusConnection} ", configuration.GetSection("EventBusConnection"));
			return serviceCollection;
		}
	}
}
