using Microsoft.AspNetCore.Builder;
using Promentum.Shared.Common.Middleware;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Promentum.Shared.Extensions
{
	public static class ConfigurePipeline
	{
		public static void ConfigureCustomExceptionMiddleware(this IApplicationBuilder app)
		{
			app.UseMiddleware<UnhandledExceptionMiddleware>();
		}
	}
}
