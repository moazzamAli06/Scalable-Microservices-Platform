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
using static OpenIddict.Abstractions.OpenIddictConstants;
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
			//.AddTokenProvider("https://www.identity.com", typeof(DataProtectorTokenProvider<ApplicationUser>));

			services.Configure<DataProtectionTokenProviderOptions>(options =>
														options.TokenLifespan = TimeSpan.FromDays(1));
			// Configure OpenIddict
			services.AddOpenIddict()
				.AddCore(options =>

				{
					options.UseEntityFrameworkCore()
					   .UseDbContext<ApplicationDbContext>().ReplaceDefaultEntities<Guid>(); ;
				})
				.AddServer(options =>

				{
					options.SetTokenEndpointUris("connect/token");
					options.SetAuthorizationEndpointUris("connect/authorize");
					options.SetUserinfoEndpointUris("connect/userinfo");
					options.AllowAuthorizationCodeFlow()
					   //.RequireProofKeyForCodeExchange()
					   .AllowRefreshTokenFlow();
					options.AcceptAnonymousClients();


					//options.AllowPasswordFlow(); // disable this before production release
					//options.AcceptAnonymousClients(); // disable this before production release
					options.RegisterScopes(Scopes.Email, Scopes.Profile, Scopes.Roles);

					options.UseAspNetCore()
					   .EnableAuthorizationEndpointPassthrough()
					   .EnableLogoutEndpointPassthrough()
					   .EnableTokenEndpointPassthrough()
					   .EnableUserinfoEndpointPassthrough();

					options.AddEncryptionKey(new SymmetricSecurityKey(
								Convert.FromBase64String("DRjd/GnduI3Efzen9V9BvbNUfc/VKgXltV7Kbk9sMkY=")));

					options.AddDevelopmentEncryptionCertificate()
							.AddDevelopmentSigningCertificate();

					// Set the access token lifetime.
					options.SetAccessTokenLifetime(TimeSpan.FromMinutes(60));
				})
				.AddValidation(options =>

				{
					options.UseLocalServer();
					options.UseAspNetCore();
				});

			return services;
		}

	}
}
