using AspNet.Security.OpenIdConnect.Primitives;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using OpenIddict.Abstractions;
using OpenIddict.Server.AspNetCore;
using System.Collections.Immutable;
using System.Security.Claims;
using static OpenIddict.Abstractions.OpenIddictConstants;
using System.Web;
using Identity.Infrastructure.Services;
using Identity.Application.Common;
using Identity.Application.Common.Contracts;

namespace Identity.API.Controllers
{
	//[Route("api/[controller]")]
	[ApiController]
	public class AuthorizationController : ControllerBase
	{
		private readonly IOpenIddictApplicationManager _applicationManager;
		private readonly IOpenIddictAuthorizationManager _authorizationManager;
		private readonly IOpenIddictScopeManager _scopeManager;
		private readonly IAuthorization _authService;

		public AuthorizationController(
		 IOpenIddictApplicationManager applicationManager,
		 IOpenIddictAuthorizationManager authorizationManager,
		 IOpenIddictScopeManager scopeManager,
		 IAuthorization authService)
		{
			_applicationManager = applicationManager;
			_authorizationManager = authorizationManager;
			_scopeManager = scopeManager;
			_authService = authService;
		}
		[HttpPost("~/connect/token")]
		public async ValueTask<IActionResult> Exchange()
        {
			var request = HttpContext.GetOpenIddictServerRequest() ??
				 throw new InvalidOperationException("The OpenID Connect request cannot be retrieved.");

			if (!request.IsAuthorizationCodeGrantType() && !request.IsRefreshTokenGrantType())
				throw new InvalidOperationException("The specified grant type is not supported.");

			var result =
				  await HttpContext.AuthenticateAsync(OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);

			var userId = result.Principal.GetClaim(Claims.Subject);

			if (string.IsNullOrEmpty(userId))
			{
				return Forbid(
				   authenticationSchemes: OpenIddictServerAspNetCoreDefaults.AuthenticationScheme,
				   properties: new AuthenticationProperties(new Dictionary<string, string?>
				   {
					   [OpenIddictServerAspNetCoreConstants.Properties.Error] = Errors.InvalidGrant,
					   [OpenIddictServerAspNetCoreConstants.Properties.ErrorDescription] =
							"Cannot find user from the token."
				   }));
			}

			var identity = new ClaimsIdentity(result.Principal.Claims,
				  authenticationType: TokenValidationParameters.DefaultAuthenticationType,
				  nameType: Claims.Name,
				  roleType: Claims.Role);

			identity.SetClaim(Claims.Subject, userId)
				  .SetClaim(Claims.Email, userId)
				  .SetClaim(Claims.Name, userId)
				  .SetClaims(Claims.Role, new List<string> { "user", "admin" }.ToImmutableArray());

			identity.SetDestinations(c => AuthorizationService.GetDestinations(identity, c));

			return SignIn(new ClaimsPrincipal(identity), OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
		}

		[HttpGet("~/connect/authorize")]
		[HttpPost("~/connect/authorize")]
		public async Task<IActionResult> Authorize()
		{
			var request = HttpContext.GetOpenIddictServerRequest() ??
				throw new InvalidOperationException("The OpenID Connect request cannot be retrieved.");

			// Retrieve the user principal stored in the authentication cookie.
			var result = await HttpContext.AuthenticateAsync(OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);

			// If the user principal can't be extracted, redirect the user to the login page.
			if (!result.Succeeded)
			{
				return Challenge(
					authenticationSchemes: OpenIddictServerAspNetCoreDefaults.AuthenticationScheme,
					properties: new AuthenticationProperties
					{
						RedirectUri = Request.PathBase + Request.Path + QueryString.Create(
							Request.HasFormContentType ? Request.Form.ToList() : Request.Query.ToList())
					});
			}

			// Create a new claims principal
			var claims = new List<Claim>
			{
				// 'subject' claim which is required
				new Claim(OpenIddictConstants.Claims.Subject, request.ClientId),
				new Claim("some claim", "some value").SetDestinations(OpenIddictConstants.Destinations.AccessToken)
			};

			var claimsIdentity = new ClaimsIdentity(claims, OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);

			var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);

			// Set requested scopes (this is not done automatically)
			claimsPrincipal.SetScopes(request.GetScopes());

			// Signing in with the OpenIddict authentiction scheme trigger OpenIddict to issue a code (which can be exchanged for an access token)
			return SignIn(claimsPrincipal, OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
		}
	}
}
