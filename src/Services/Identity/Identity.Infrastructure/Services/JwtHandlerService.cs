using Identity.Application.Common.Contracts;
using Identity.Application.Common.Models;
using Identity.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using Org.BouncyCastle.Bcpg.OpenPgp;
using Promentum.Shared.Settings;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Identity.Infrastructure.Services
{
    public class JwtHandlerService : IJwtHandlerService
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

        public async Task<JwtAuthResult> GetTokenAsync(ApplicationUser user, string sessionId)
        {
            var claims = await GetClaimsAsync(user, sessionId);
            var jwt = new JwtSecurityToken(
                issuer: _jwtSettings.Issuer,
                //audience: string.Join(",", _jwtSettings.Audience), // Single string with comma-separated values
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

        private async Task<List<Claim>> GetClaimsAsync(ApplicationUser user, string sessionId)
        {
            var claims = new List<Claim>
            {
				//new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
				
				//new Claim(JwtRegisteredClaimNames.Iss, GetConfigurationValue("JwtSettings:Issuer")),
				new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Name),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Sid, sessionId),

            };

            foreach(var jwtAudience in _jwtSettings.Audience)
            {
                claims.Add(new Claim(JwtRegisteredClaimNames.Aud, jwtAudience));
            }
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

        public async Task<JwtAuthResult> Refresh(string userId, string accessToken, string sessionId)
        {
            var (principal, jwtToken) = DecodeJwtToken(accessToken);
            if (jwtToken == null || !jwtToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256Signature, StringComparison.OrdinalIgnoreCase))
            {
                throw new SecurityTokenException("Invalid token");
            }

            //var tokenExp = DateTimeOffset.FromUnixTimeSeconds(
            //	Convert.ToInt64(principal.Claims.Single(x => x.Type == JwtRegisteredClaimNames.Exp).Value))
            //	.UtcDateTime;
            var user = await _userManager.FindByIdAsync(userId);
            //var userName = principal.Identity?.Name;
            if (principal.Claims.Single(x => x.Type == ClaimTypes.Email).Value != user.Email)
            {
                throw new SecurityTokenException("Invalid token");
            }

            return await GetTokenAsync(user, sessionId);
        }

        private (ClaimsPrincipal, JwtSecurityToken?) DecodeJwtToken(string token, bool allowExpired = false)
        {
            if (string.IsNullOrWhiteSpace(token))
            {
                throw new SecurityTokenException("Invalid token");
            }

            var tokenHandler = new JwtSecurityTokenHandler();
            var validationParameters = new TokenValidationParameters
            {
                RequireExpirationTime = true,
                ValidateIssuer = true,
                ValidateLifetime = allowExpired, // Allow expired tokens only when refreshing
                ValidIssuer = _jwtSettings.Issuer,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.SecurityKey)),
                ValidateAudience = false,
                ClockSkew = TimeSpan.FromMinutes(1)
            };

            try
            {
                var principal = tokenHandler.ValidateToken(token, validationParameters, out var validatedToken);
                return (principal, validatedToken as JwtSecurityToken);
            }
            catch (SecurityTokenExpiredException)
            {
                if (allowExpired)
                {
                    var jwtToken = tokenHandler.ReadToken(token) as JwtSecurityToken;
                    var principal = new ClaimsPrincipal(new ClaimsIdentity(jwtToken.Claims, "jwt"));
                    return (principal, jwtToken);
                }

                throw;
            }
        }

        public IEnumerable<string> GetPermissionsForRole(string role)
        {
            //var rolesPolicies = RolesPolicies.GetRoles();
            List<string> roles = new List<string>();
            var rolesPolicies = Permission.GetRoles().Where(x => x.Key == role).Select(x => x.Value);

            foreach (var item in rolesPolicies)
            {
                foreach (var innerItem in item)
                {
                    foreach (var action in innerItem.Value)
                    {
                        roles.Add($"{innerItem.Key}.{action}");
                    }
                }
            }
            //return rolesPolicies?.ContainsKey(role) == true
            //	? rolesPolicies[role].Permissions
            //	: Enumerable.Empty<string>();

            return roles;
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
}
