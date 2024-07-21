using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Promentum.Shared.Extensions
{
	public static class ConfigureApiVersion
	{
		public static IServiceCollection ConfigureVersion(this IServiceCollection serviceCollection, ApiVersion version, bool assumeDefaultVersionWhenUnspecified)
		{
			return serviceCollection.AddApiVersioning(config =>
			{
				config.DefaultApiVersion = version;
				config.AssumeDefaultVersionWhenUnspecified = assumeDefaultVersionWhenUnspecified;
				config.ReportApiVersions = true;
			});
		}
	}
}
