using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Hosting;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Promentum.Shared.Extensions
{
	public static class ConfigureLogging
	{
		public static IHostBuilder AddLogging(this IHostBuilder hostBuilder)
		{
			return hostBuilder.UseSerilog((context, services, configuration) => configuration
				.ReadFrom.Configuration(context.Configuration)
				.ReadFrom.Services(services)
				.Enrich.FromLogContext()
				.WriteTo.Console());
		}

		public static void ConfigureRequestLogging(this IApplicationBuilder app)
		{
			app.UseSerilogRequestLogging();
		}
	}
}
