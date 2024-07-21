using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Promentum.Shared.Extensions
{
	public static class CorsConfiguration
	{
		public static IServiceCollection ConfigureCorsPolicy(this IServiceCollection services,
			IConfiguration configuration, string policyName)
		{
			//services.AddCors(config =>
			//	config.AddPolicy(policyName,
			//		p => p.AllowAnyOrigin()
			//			.AllowAnyMethod()
			//			.AllowAnyHeader()));

			return services;
		}
	}
}
