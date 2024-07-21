using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Promentum.Shared.Extensions
{
	public static class ConfigureMapper
	{
		public static IServiceCollection ConfigureAutoMapper(this IServiceCollection services, Type assembly)
		{
			return services.AddAutoMapper(assembly);
		}
	}
}
