using Identity.Application.Common.Models;
using Identity.Domain.Entities;
using Identity.Domain.Settings;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Identity.Infrastructure.Services
{
	public class JwtHandlerService
	{
		private readonly JwtSettings _jwtSettings;
		private readonly UserManager<ApplicationUser> _userManager;

		public JwtHandlerService(
			IOptions<JwtSettings> jwtSettings,
			UserManager<ApplicationUser> userManager)
		{
			_jwtSettings = jwtSettings.Value;
			_userManager = userManager;
		}

		public async Task<JwtAuthResult> GetTokenAsync(ApplicationUser user)
		{
			var claims = await GetClaimsAsync(user);
			var jwt = new JwtSecurityToken(
				issuer: _jwtSettings.Issuer,
				audience: _jwtSettings.Audience,
				expires: DateTime.UtcNow.AddMinutes(_jwtSettings.AccessTokenExpiryMinutes),
				claims: claims,
				signingCredentials: GetSigningCredentials());

			var accessToken = new JwtSecurityTokenHandler().WriteToken(jwt);

			var refreshToken = new RefreshToken
			{
				UserName = user.UserName,
				TokenString = GenerateRefreshTokenString(),
				CreatedAt = DateTime.UtcNow,
				ExpireAt = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpiryDays)
			};

			return new JwtAuthResult
			{
				AccessToken = accessToken,
				RefreshToken = refreshToken
			};
		}

		private async Task<List<Claim>> GetClaimsAsync(ApplicationUser user)
		{
			var claims = new List<Claim>
			{
				//new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
				//new Claim(JwtRegisteredClaimNames.Sub, user.UserName),
				//new Claim(JwtRegisteredClaimNames.Iss, GetConfigurationValue("JwtSettings:Issuer")),
				new Claim(ClaimTypes.Name, user.UserName),
				new Claim(ClaimTypes.Sid, user.Id.ToString()),

			};

			var roles = await _userManager.GetRolesAsync(user);
			foreach (var role in roles)
			{
				claims.Add(new Claim(ClaimTypes.Role, role));
				var permissions = GetPermissionsForRole(role);
				foreach (var permission in permissions)
				{
					claims.Add(new Claim("permission", permission));
				}
			}

			return claims;
		}

		public async Task<JwtAuthResult> Refresh(ApplicationUser user, string accessToken)
		{
			var (principal, jwtToken) = DecodeJwtToken(accessToken);
			if (jwtToken == null || !jwtToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256Signature, StringComparison.OrdinalIgnoreCase))
			{
				throw new SecurityTokenException("Invalid token");
			}

			var tokenExp = DateTimeOffset.FromUnixTimeSeconds(
				Convert.ToInt32(principal.Claims.Single(x => x.Type == JwtRegisteredClaimNames.Exp).Value))
				.DateTime;

			var userName = principal.Identity?.Name;
			if (principal.Claims.Single(x => x.Type == ClaimTypes.Name).Value != userName || tokenExp < DateTime.UtcNow)
			{
				throw new SecurityTokenException("Invalid token");
			}

			return await GetTokenAsync(user);
		}

		private (ClaimsPrincipal, JwtSecurityToken?) DecodeJwtToken(string token)
		{
			if (string.IsNullOrWhiteSpace(token))
			{
				throw new SecurityTokenException("Invalid token");
			}

			var tokenHandler = new JwtSecurityTokenHandler();
			var parseToken = tokenHandler.ReadToken(token);
			var iss = _jwtSettings.Issuer;
			var principal = tokenHandler.ValidateToken(token,
				new TokenValidationParameters
				{
					RequireExpirationTime = true,
					ValidateIssuer = false,
					ValidateLifetime = true,
					ValidIssuer = _jwtSettings.Issuer,
					ValidateIssuerSigningKey = true,
					IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.SecurityKey)),
					ValidAudience = _jwtSettings.Audience,
					ValidateAudience = true,
					ClockSkew = TimeSpan.FromMinutes(1)
				},
				out var validatedToken);

			return (principal, validatedToken as JwtSecurityToken);
		}

		public IEnumerable<string> GetPermissionsForRole(string role)
		{
			var jsonFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "roles_policies.json");

			if (!File.Exists(jsonFilePath))
				throw new FileNotFoundException("Roles policies file not found.");

			var jsonContent = File.ReadAllText(jsonFilePath);
			var rolesPolicies = JsonConvert.DeserializeObject<RolesPolicies>(jsonContent);

			return rolesPolicies?.Roles.ContainsKey(role) == true
				? rolesPolicies.Roles[role].Permissions
				: Enumerable.Empty<string>();
		}

		private SigningCredentials GetSigningCredentials()
		{
			var key = Encoding.UTF8.GetBytes(_jwtSettings.SecurityKey);
			var secret = new SymmetricSecurityKey(key);
			return new SigningCredentials(secret, SecurityAlgorithms.HmacSha256Signature);
		}

		private static string GenerateRefreshTokenString()
		{
			var randomNumber = new byte[32];
			using var randomNumberGenerator = RandomNumberGenerator.Create();
			randomNumberGenerator.GetBytes(randomNumber);
			return Convert.ToBase64String(randomNumber);
		}
	}

	public class JwtAuthResult
	{
		[JsonPropertyName("accessToken")]
		public string AccessToken { get; set; } = string.Empty;

		[JsonPropertyName("refreshToken")]
		public RefreshToken RefreshToken { get; set; } = new();
	}

	public class RefreshToken
	{
		[JsonPropertyName("username")]
		public string UserName { get; set; } = string.Empty;

		[JsonPropertyName("tokenString")]
		public string TokenString { get; set; } = string.Empty;
		[JsonPropertyName("createdAt")]
		public DateTime CreatedAt { get; set; }

		[JsonPropertyName("expireAt")]
		public DateTime ExpireAt { get; set; }
	}
}
