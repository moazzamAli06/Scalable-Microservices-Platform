using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;
using OpenIddict.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Identity.Application.Common.Contracts
{
	public interface IAuthorization
	{
		IDictionary<string, StringValues> ParseOAuthParameters(HttpContext httpContext, List<string>? excluding = null);
		string BuildRedirectUrl(HttpRequest request, IDictionary<string, StringValues> oAuthParameters);
		bool IsAuthenticated(AuthenticateResult authenticateResult, OpenIddictRequest request);
	}
}
