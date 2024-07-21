using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using OpenIddict.Abstractions;
using OpenIddict.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static OpenIddict.Abstractions.OpenIddictConstants;

namespace Identity.Persistence.Seeds
{
	public class SeedData
	{
		//public static async Task Initialize(IServiceProvider serviceProvider)
		//{
		//using (var scope = serviceProvider.CreateScope())
		//{
		//	var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
		//	var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

		//	context.Database.EnsureCreated();

		//	//var user = new IdentityUser("admin");
		//	//await userManager.CreateAsync(user, "Password123!");

		//	var manager = scope.ServiceProvider.GetRequiredService<IOpenIddictApplicationManager>();

		//	var client = await manager.FindByClientIdAsync("spa-client");
		//	if (client == null)
		//	{
		//		await manager.CreateAsync(new OpenIddictApplicationDescriptor
		//		{
		//			ClientId = "spa-client",
		//			DisplayName = "SPA Client",
		//			RedirectUris = { new Uri("https://localhost:4200/signin-oidc") },
		//			PostLogoutRedirectUris = { new Uri("https://localhost:5002/signout-callback-oidc") },
		//			Permissions =
		//		{
		//			OpenIddictConstants.Permissions.Endpoints.Authorization,
		//			OpenIddictConstants.Permissions.Endpoints.Token,
		//			OpenIddictConstants.Permissions.GrantTypes.AuthorizationCode,
		//			OpenIddictConstants.Permissions.GrantTypes.RefreshToken,
		//			OpenIddictConstants.Permissions.Scopes.Profile,
		//			OpenIddictConstants.Permissions.Scopes.Email
		//		}
		//		});
		//	}
		//}

		private readonly IServiceProvider _serviceProvider;

		public SeedData(IServiceProvider serviceProvider)
		{
			_serviceProvider = serviceProvider;
		}

		public async Task AddScopes()
		{

			await using var scope = _serviceProvider.CreateAsyncScope();
			var manager = scope.ServiceProvider.GetRequiredService<IOpenIddictScopeManager>();
			var apiScope = await manager.FindByNameAsync("api1");

			if (apiScope != null)
			{
				await manager.DeleteAsync(apiScope);
			}

			await manager.CreateAsync(new OpenIddictScopeDescriptor
			{
				DisplayName = "Api scope",
				Name = "api1",
				Resources =
			{
			   "resource_server_1"
			}
			});
		}

		public async Task AddClients()
		{

			await using var scope = _serviceProvider.CreateAsyncScope();
			var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

			await context.Database.EnsureCreatedAsync();

			var manager = scope.ServiceProvider.GetRequiredService<IOpenIddictApplicationManager>();
			var client = await manager.FindByClientIdAsync("web-client");

			if (client != null)
			{
				await manager.DeleteAsync(client);
			}

			client = await manager.FindByClientIdAsync("oidc-debugger");

			if (client != null)
			{
				await manager.DeleteAsync(client);
			}

			await manager.CreateAsync(new OpenIddictApplicationDescriptor
			{
				ClientId = "web-client",
				ClientSecret = "901564A5-E7FE-42CB-B10D-61EF6A8F3654",
				ConsentType = ConsentTypes.Explicit,
				DisplayName = "SPA client application",
				//ClientType = OpenIddictConstants.ClientTypes.Confidential,
				RedirectUris =
			{
			   new Uri("https://localhost:44315/swagger/oauth2-redirect.html")
			},
				PostLogoutRedirectUris =
			{
			   new Uri("https://localhost:4200/resources")
			},
				Permissions =
			{
				Permissions.Endpoints.Authorization,
				Permissions.Endpoints.Logout,
				Permissions.Endpoints.Token,
				Permissions.GrantTypes.AuthorizationCode,
				Permissions.ResponseTypes.Code,
				Permissions.Scopes.Email,
				Permissions.Scopes.Profile,
				Permissions.Scopes.Roles,
				Permissions.Endpoints.Token,
				Permissions.Endpoints.Introspection,
				Permissions.Endpoints.Revocation,
				Permissions.GrantTypes.ClientCredentials,
				Permissions.GrantTypes.RefreshToken,
				$"{Permissions.Prefixes.Scope}api1"
			},
				//Requirements =
				//{
				//	Requirements.Features.ProofKeyForCodeExchange
				//}
			});


			await manager.CreateAsync(new OpenIddictApplicationDescriptor
			{
				ClientId = "oidc-debugger",
				ClientSecret = "901564A5-E7FE-42CB-B10D-61EF6A8F3654",
				ConsentType = ConsentTypes.Explicit,
				DisplayName = "Postman client application",
				RedirectUris =
		 {
			new Uri("https://oidcdebugger.com/debug")
		 },
				PostLogoutRedirectUris =
		 {
			new Uri("https://oauth.pstmn.io/v1/callback")
		 },
				Permissions =
		 {
			Permissions.Endpoints.Authorization,
			Permissions.Endpoints.Logout,
			Permissions.Endpoints.Token,
			Permissions.GrantTypes.AuthorizationCode,
			Permissions.ResponseTypes.Code,
			Permissions.Scopes.Email,
			Permissions.Scopes.Profile,
			Permissions.Scopes.Roles,
			Permissions.Endpoints.Token,
			Permissions.Endpoints.Introspection,
			Permissions.Endpoints.Revocation,
			Permissions.GrantTypes.ClientCredentials,
			Permissions.GrantTypes.RefreshToken,
			$"{Permissions.Prefixes.Scope}api1"
		 },
				//Requirements =
				//{
				//	Requirements.Features.ProofKeyForCodeExchange
				//}
			});
		}
	}
}
