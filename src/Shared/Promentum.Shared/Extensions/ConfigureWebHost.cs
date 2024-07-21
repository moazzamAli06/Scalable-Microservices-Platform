using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Promentum.Shared.Extensions
{
	public static class ConfigureWebHost
	{
		public static IHostBuilder CreateDefaultHostBuilder(string[] args)
		{
			return Host.CreateDefaultBuilder(args)
				.AddLogging();
		}

	}
}
