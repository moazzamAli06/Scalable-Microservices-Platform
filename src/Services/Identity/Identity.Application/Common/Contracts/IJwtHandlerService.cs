using Identity.Application.Common.Models;
using Identity.Domain.Entities;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Identity.Application.Common.Contracts
{
	public interface IJwtHandlerService
	{
		Task<JwtAuthResult> GetTokenAsync(ApplicationUser user, string sessionId, bool rememberMe = false);
		IEnumerable<string> GetPermissionsForRole(string role);
		Task<JwtAuthResult> Refresh(string userId, string accessToken, string sessionId, bool rememberMe = false);
	}
}
