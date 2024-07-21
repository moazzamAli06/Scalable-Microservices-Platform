using AutoMapper;
using Identity.Application.Common.Contracts;
using Identity.Application.Common.Handlers;
using Identity.Application.Common.Models;
using Identity.Application.Common.Models.Response;
using Identity.Domain.Entities;
using Identity.Persistence;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration.UserSecrets;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using Promentum.Shared.Common.Exceptions;
using Promentum.Shared.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Identity.Infrastructure.Services
{
	public class UserService : IUserService
	{
		private readonly IMapper _mapper;
		private readonly ApplicationDbContext _context;
		private readonly ILogger<UserService> _logger;
		private readonly JwtHandlerService _jwtHandlerService;
		private readonly UserManager<ApplicationUser> _userManager;
		private readonly ApplicationUrlSettings _applicationUrlSettings;

		public UserService(
			IMapper mapper,
			ApplicationDbContext applicationDbContext,
			ILogger<UserService> logger,
			JwtHandlerService jwtHandlerService, UserManager<ApplicationUser> userManager, IOptions<ApplicationUrlSettings> applicationUrlSettings)
		{
			_mapper = mapper;
			_context = applicationDbContext;
			_logger = logger;
			_jwtHandlerService = jwtHandlerService;
			_userManager = userManager;
			_applicationUrlSettings = applicationUrlSettings.Value;
		}
		public async Task<GenericResponse<LoginResult>> Login(string email, string password)
		{
			try
			{
				var user = await _userManager.FindByNameAsync(email);
				if (user == null || !await _userManager.CheckPasswordAsync(user, password))
					throw new ApiException("Invalid Email or Password.");
				var jwt = await _jwtHandlerService.GetTokenAsync(user);

				if (jwt != null && jwt.RefreshToken != null)
				{
					AddOrUpdateRefreshTokenAsync(user.Id, jwt.RefreshToken);
				}
				return new GenericResponse<LoginResult>()
				{
					Data = new LoginResult
					{
						AccessToken = jwt.AccessToken,
						RefreshToken = jwt.RefreshToken.TokenString
					},
					Succeeded = true,
					Message = "Login successful",
				};
			}
			catch (Exception)
			{
				throw;
			}

		}

		public async Task<GenericResponse<LoginResult>> Register(RegisterModel request)
		{
			try
			{
				var user = new ApplicationUser
				{
					UserName = request.Email,
					Email = request.Email,
					FirstName = request.Username,
					LastName = string.Empty,
					IsActive = true,
					City = string.Empty,
					Country = string.Empty,
					DateOfBirth = null,
					CreatedDateTime = DateTime.UtcNow,
					Latitude = 0,
					Longitude = 0,
					PhoneNumber = string.Empty
				};
				var userExists = await _userManager.FindByEmailAsync(request.Email);

				if (userExists != null)
				{
					throw new AlreadyExistsException("Email address already in use");
				}
				var result = await _userManager.CreateAsync(user, request.Password);
				if (!result.Succeeded)
					throw new ApiException(result.Errors.Select(x => x.Description).ToList().ToString());

				await _userManager.AddToRoleAsync(user, request.Role);

				var permissions = _jwtHandlerService.GetPermissionsForRole(GetApplicationRoles().First(x => x == "User"));
				foreach (var permission in permissions)
				{
					await _userManager.AddClaimAsync(user, new Claim("permission", permission));
				}
				var jwt = await _jwtHandlerService.GetTokenAsync(user);
				if (jwt != null && jwt.RefreshToken != null)
				{
					AddOrUpdateRefreshTokenAsync(user.Id, jwt.RefreshToken);
				}
				return new GenericResponse<LoginResult>()
				{
					Data = new LoginResult
					{
						AccessToken = jwt.AccessToken,
						RefreshToken = jwt.RefreshToken.TokenString
					},
					Succeeded = true,
					Message = "User registered successful",
				};
			}
			catch (Exception)
			{
				throw;
			}
		}
		public async Task<GenericResponse<LoginResult>> RefreshToken(RefreshTokenRequest request)
		{
			if (request == null || string.IsNullOrWhiteSpace(request.RefreshToken))
			{
				throw new ApiException("Refresh token is required");
			}

			if (string.IsNullOrEmpty(request.UserName))
			{
				throw new ApiException("User not found");
			}

			var user = await _userManager.FindByNameAsync(request.UserName);
			if (user == null)
			{
				throw new ApiException("User not found");
			}

			var existingRefreshToken = await _context.RefreshTokens.FirstAsync(x => x.Token == request.RefreshToken && x.Revoked == null);
			if (existingRefreshToken != null)
			{
				if (string.IsNullOrEmpty(existingRefreshToken.Token))
				{
					throw new ApiException("Refresh token not found");
				}

				var isValid = existingRefreshToken.IsActive;
				if (!isValid)
				{
					existingRefreshToken.Revoked = DateTime.UtcNow;
					await _context.SaveChangesAsync();
					throw new ApiException("Invalid refresh token");
				}
			}
			try
			{
				var jwtResult = await _jwtHandlerService.Refresh(user, request.AccessToken);
				if (jwtResult != null && jwtResult.RefreshToken != null)
				{
					AddOrUpdateRefreshTokenAsync(user.Id, jwtResult.RefreshToken);
				}
				return new GenericResponse<LoginResult>()
				{
					Data = new LoginResult
					{
						AccessToken = jwtResult.AccessToken,
						RefreshToken = jwtResult.RefreshToken.TokenString
					},
					Succeeded = true,
					Message = "User token generated",
				};
			}
			catch (SecurityTokenException ex)
			{
				throw new ApiException(ex.Message);
			}
		}
		public async Task<GenericResponse<string>> GenerateConfirmEmail(string email)
		{
			try
			{
				var user = await _userManager.FindByEmailAsync(email);
				if (user == null)
					throw new ApiException("User not found");

				var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);

				code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));

				/// Note: Update the following url according to client application
				//var callbackUrl = $"{_applicationUrlSettings.ClientApplication}/Account/ResetPassword?code={code}&userid={user.Id}";

				//  Note: Implement email service first 
				//sendService.SendMail(input.Email, "Reset Password | Innovus", $"Please reset your password by <a href='{HtmlEncoder.Default.Encode(callbackUrl)}'>clicking here</a>.");

				return new GenericResponse<string>("Request sent to verify Email address");
			}
			catch (Exception)
			{

				throw;
			}
		}
		public async Task<GenericResponse<string>> ConfirmEmail(string userId, string verificationCode)
		{
			try
			{
				var user = await _userManager.FindByIdAsync(userId);
				if (user == null)
					throw new ApiException("User not found");

				var result = await _userManager.ConfirmEmailAsync(user, verificationCode);
				if (!result.Succeeded)
					throw new ApiException(result.Errors.Select(x => x.Description).ToList().ToString());

				return new GenericResponse<string>("Email confirmed successfully");
			}
			catch (Exception)
			{

				throw;
			}
		}

		public async Task<GenericResponse<string>> ForgotPassword(string userEmail)
		{
			try
			{
				var user = await _userManager.FindByNameAsync(userEmail);
				if (user == null || !user.EmailConfirmed)
				{
					// Don't reveal that the user does not exist or is not confirmed  
					throw new ApiException("Invalid request");
				}

				// For more information on how to enable account confirmation and password reset please  
				// visit https://go.microsoft.com/fwlink/?LinkID=532713  

				var code = await _userManager.GeneratePasswordResetTokenAsync(user);
				code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));

				/// Note: Update the following url according to client application
				//var callbackUrl = $"{_applicationUrlSettings.ClientApplication}/Account/ResetPassword?code={code}&userid={user.Id}";

				//  Note: Implement email service first 
				//sendService.SendMail(input.Email, "Reset Password | Innovus", $"Please reset your password by <a href='{HtmlEncoder.Default.Encode(callbackUrl)}'>clicking here</a>.");
				return new GenericResponse<string>("Email sent");
			}
			catch (Exception ex)
			{
				throw;
			}
		}
		public async Task<GenericResponse<string>> ResetPassword(string userEmail, string code, string password)
		{
			try
			{
				var user = await _userManager.FindByEmailAsync(userEmail);
				if (user == null)
				{
					// Don't reveal that the user does not exist  
					throw new ApiException("user doesn't exist");
				}

				var result = await _userManager.ResetPasswordAsync(user, code, password);
				if (!result.Succeeded)
				{
					throw new ApiException("Password reset doesn't successful");
				}
				return new GenericResponse<string> { Message = "Password reset complete", StatusCode = StatusCodes.Status200OK, Succeeded = true };
			}
			catch (Exception)
			{
				throw;
			}
		}
		public Task<bool> IsUserActive(string userName)
		{
			throw new NotImplementedException();
		}

		//public Task<bool> IsUserAllowedToLogin(string userName)
		//{
		//	throw new NotImplementedException();
		//}

		//public Task<string> ResendConfirmationEmail(string userEmail)
		//{
		//	throw new NotImplementedException();
		//}

		//public Task<GenericResponse<string>> ResendResetPasswordEmail(string userEmail)
		//{
		//	throw new NotImplementedException();
		//}

		private async void AddOrUpdateRefreshTokenAsync(Guid userId, RefreshToken refreshToken)
		{
			var validUserRefreshToken = await _context.RefreshTokens.FirstAsync(x => x.UserId == userId && x.Revoked == null);

			if (validUserRefreshToken == null)
			{
				await _context.RefreshTokens.AddAsync(new ApplicationRefreshToken
				{
					UserId = userId,
					Token = refreshToken.TokenString,
					Expires = refreshToken.ExpireAt,
					Created = refreshToken.CreatedAt,
					Revoked = null
				});
			}
			else
			{
				if(validUserRefreshToken.Expires > DateTime.UtcNow)
				{
					validUserRefreshToken.Token = refreshToken.TokenString;
					validUserRefreshToken.Expires = refreshToken.ExpireAt;
					validUserRefreshToken.Revoked = null;
				}
				else
				{
					validUserRefreshToken.Revoked = DateTime.UtcNow;
					await _context.RefreshTokens.AddAsync(new ApplicationRefreshToken
					{
						UserId = userId,
						Token = refreshToken.TokenString,
						Expires = refreshToken.ExpireAt,
						Created = refreshToken.CreatedAt,
						Revoked = null
					});
				}
				
				_context.Entry(RefreshToken).State = EntityState.Modified;
			}
			await _context.SaveChangesAsync();
		}
		private IEnumerable<string> GetApplicationRoles()
		{
			var jsonFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "roles_policies.json");

			if (!File.Exists(jsonFilePath))
				throw new FileNotFoundException("Roles policies file not found.");

			var jsonContent = File.ReadAllText(jsonFilePath);
			var rolesPolicies = JsonConvert.DeserializeObject<RolesPolicies>(jsonContent);

			return rolesPolicies?.Roles != null
				? rolesPolicies.Roles.Select(x => x.Key).ToList()
				: Enumerable.Empty<string>();
		}


	}
}
