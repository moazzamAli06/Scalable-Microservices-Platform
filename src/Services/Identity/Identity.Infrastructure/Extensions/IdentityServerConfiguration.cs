using Identity.Domain.Entities;
using Identity.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace Identity.Infrastructure.Extensions
{
	public static class IdentityServerConfiguration
	{
		public static IServiceCollection ConfigureIdentityServer(this IServiceCollection services,
		   IWebHostEnvironment hostingEnvironment,
		   IConfiguration configuration)
		{
			// Register the Identity services
			services.AddIdentity<ApplicationUser, ApplicationRole>()
				.AddEntityFrameworkStores<ApplicationDbContext>()
				.AddTokenProvider<DataProtectorTokenProvider<ApplicationUser>>(TokenOptions.DefaultProvider);

			services.Configure<DataProtectionTokenProviderOptions>(options =>
														options.TokenLifespan = TimeSpan.FromDays(1));
			return services;
		}

	}
}
