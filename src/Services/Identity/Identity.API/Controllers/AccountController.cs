using Identity.Application.Common.Models;
using Identity.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;
using System.Threading.Tasks;
using Identity.Application.Common.Handlers;
using Microsoft.AspNetCore.WebUtilities;
using System.Text.Encodings.Web;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using Identity.Infrastructure.Services;
using Identity.Application.Common.Contracts;

namespace Identity.API.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class AccountController : ControllerBase
	{
		private readonly IUserService _userService;

		public AccountController(IUserService userService)
		{
			_userService = userService;
		}

		[HttpPost("register")]
		public async Task<IActionResult> Register([FromBody] RegisterModel model)
		{
			if (model == null) return BadRequest("Invalid model");

			try
			{
				var response = _userService.Register(model);
				return Ok(response);
			}
			catch (Exception)
			{

				throw;
			}
			//var user = new ApplicationUser
			//{
			//	UserName = model.Email,
			//	Email = model.Email,
			//	FirstName = model.Username,
			//	LastName = string.Empty,
			//	IsActive = true,
			//	City = string.Empty,
			//	Country = string.Empty,
			//	DateOfBirth = null,
			//	CreatedDateTime = DateTime.UtcNow,
			//	Latitude = 0,
			//	Longitude = 0,
			//	PhoneNumber = string.Empty
			//};
			//var userExists = await _userManager.FindByEmailAsync(model.Email);

			//if (userExists != null)
			//{
			//	return BadRequest("Email address already in use");
			//}
			//var result = await _userManager.CreateAsync(user, model.Password);
			//if (!result.Succeeded)
			//	return BadRequest(result.Errors);

			//await _userManager.AddToRoleAsync(user, model.Role);

			//var permissions = _jwtHandler.GetPermissionsForRole(model.Role);
			//foreach (var permission in permissions)
			//{
			//	await _userManager.AddClaimAsync(user, new Claim("permission", permission));
			//}
		}

		[HttpPost("login")]
		public async Task<IActionResult> Login([FromBody] LoginModel model)
		{
			if (model == null) return BadRequest("Invalid model");

			try
			{
				var respones = await _userService.Login(model.Email, model.Password);
				return Ok(respones);
			}
			catch (Exception)
			{
				return Unauthorized();
			}
			//var user = await _userManager.FindByNameAsync(model.Email);
			//if (user == null || !await _userManager.CheckPasswordAsync(user, model.Password))
			//	return Unauthorized(new LoginResult
			//	{

			//	});

			//var jwt = await _jwtHandler.GetTokenAsync(user);
			//await _userManager.RemoveAuthenticationTokenAsync(user, "https://www.identity.com", "RefreshToken");
			//var newRefreshToken = await _userManager.GenerateUserTokenAsync(user, "https://www.identity.com", "RefreshToken");
			//var response = await _userManager.SetAuthenticationTokenAsync(user, "https://www.identity.com", "RefreshToken", newRefreshToken);

			//return Ok(new LoginResult
			//{
			//	AccessToken = jwt.AccessToken,
			//	RefreshToken = jwt.RefreshToken.TokenString
			//});
		}

		[HttpPost("refresh-token")]
		[Authorize]
		public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequest request)
		{
			if (request == null)
				return BadRequest();
			try
			{
				var accessToken = await HttpContext.GetTokenAsync("Bearer", "access_token");
				request.AccessToken = !string.IsNullOrEmpty(accessToken) ? accessToken : string.Empty;
				request.UserName = User.Identity?.Name;
				var response = await _userService.RefreshToken(request);
				return Ok(response);
			}
			catch (Exception ex)
			{

				return StatusCode(500, $"{ex.Message}");
			}
			//if (request == null || string.IsNullOrWhiteSpace(request.RefreshToken))
			//{
			//	return Unauthorized(new { error = "Refresh token is required." });
			//}

			//var userName = User.Identity?.Name;
			//if (string.IsNullOrEmpty(userName))
			//{
			//	return Unauthorized(new { error = "User not found." });
			//}

			//var user = await _userManager.FindByNameAsync(userName);
			//if (user == null)
			//{
			//	return Unauthorized(new { error = "User not found." });
			//}

			//var accessToken = await HttpContext.GetTokenAsync("Bearer", "access_token");
			//if (string.IsNullOrEmpty(accessToken))
			//{
			//	return Unauthorized(new { error = "Access token is required." });
			//}

			//var existingRefreshToken = await _userManager.GetAuthenticationTokenAsync(user, "https://www.identity.com", "RefreshToken");
			//var ss = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(request.RefreshToken));
			//if (string.IsNullOrEmpty(existingRefreshToken))
			//{
			//	return Unauthorized(new { error = "Refresh token not found." });
			//}

			//var isValid = await _userManager.VerifyUserTokenAsync(user, "https://www.identity.com", "RefreshToken", request.RefreshToken);
			//if (!isValid)
			//{
			//	return BadRequest(new { error = "Invalid refresh token." });
			//}

			//try
			//{
			//	var jwtResult = await _jwtHandler.Refresh(user, accessToken);
			//	return Ok(new LoginResult
			//	{
			//		AccessToken = jwtResult.AccessToken,
			//		RefreshToken = jwtResult.RefreshToken.TokenString
			//	});
			//}
			//catch (SecurityTokenException ex)
			//{
			//	return Unauthorized(new { error = ex.Message });
			//}
		}
		[HttpPost("request-confirm-email")]
		[Authorize]
		public async Task<IActionResult> RequestConfimrEmail()
		{
			var email = HttpContext.Request.Form["email"];
			if (string.IsNullOrEmpty(email))
			{
				return BadRequest(new { error = "Invalid request" });
			}
			try
			{
				var response = await _userService.GenerateConfirmEmail(email);
				return Ok(response);
			}
			catch (Exception ex)
			{

				return StatusCode(500, $"{ex.Message}");
			}
			//var user = await _userManager.FindByEmailAsync(email);
			//if (user == null || !(await _userManager.IsEmailConfirmedAsync(user)))
			//{
			//	// Don't reveal that the user does not exist or is not confirmed  
			//	return BadRequest(new { error = "Invalid request" });
			//}

			//// For more information on how to enable account confirmation and password reset please  
			//// visit https://go.microsoft.com/fwlink/?LinkID=532713  

			//var code = await _userManager.GeneratePasswordResetTokenAsync(user);
			//code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));

			///// Note: Update the following url according to client application
			//var callbackUrl = $"{Request.Scheme}://{this.Request.Host}/Account/ResetPassword?code={code}&userid={user.Id}";

			////  Note: Implement email service first 
			////sendService.SendMail(input.Email, "Reset Password | Innovus", $"Please reset your password by <a href='{HtmlEncoder.Default.Encode(callbackUrl)}'>clicking here</a>.");

			//return Ok("Request sent");
		}
		[HttpPost("confirm-email")]
		public async Task<IActionResult> ConfirmEmail([FromBody] ConfirmEmailModel model)
		{
			if (model == null) return BadRequest("Invalid model");
			try
			{
				var response = _userService.ConfirmEmail(model.UserId, model.Code);
				return Ok(response);
			}
			catch (Exception ex)
			{
				return StatusCode(500, $"{ex.Message}");
			}
			//var user = await _userManager.FindByIdAsync(model.UserId);
			//if (user == null)
			//	return BadRequest("User not found");

			//var result = await _userManager.ConfirmEmailAsync(user, model.Token);
			//if (!result.Succeeded)
			//	return BadRequest(result.Errors);

			//return Ok("Email confirmed successfully");
		}
		[HttpPost("forgot-password")]
		public async Task<IActionResult> ForgotPassword()
		{
			var email = HttpContext.Request.Form["email"];
			if (string.IsNullOrEmpty(email))
			{
				return BadRequest(new { error = "Invalid request" });
			}
			try
			{
				var response = await _userService.ForgotPassword(email);
				return Ok(response);
			}
			catch (Exception ex)
			{

				return StatusCode(500, $"{ex.Message}");
			}
			//var user = await _userManager.FindByEmailAsync(email);
			//if (user == null || !(await _userManager.IsEmailConfirmedAsync(user)))
			//{
			//	// Don't reveal that the user does not exist or is not confirmed  
			//	return BadRequest(new { error = "Invalid request" });
			//}

			//// For more information on how to enable account confirmation and password reset please  
			//// visit https://go.microsoft.com/fwlink/?LinkID=532713  

			//var code = await _userManager.GeneratePasswordResetTokenAsync(user);
			//code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));

			///// Note: Update the following url according to client application
			//var callbackUrl = $"{Request.Scheme}://{this.Request.Host}/Account/ResetPassword?code={code}&userid={user.Id}";

			////  Note: Implement email service first 
			////sendService.SendMail(input.Email, "Reset Password | Innovus", $"Please reset your password by <a href='{HtmlEncoder.Default.Encode(callbackUrl)}'>clicking here</a>.");

			//return Ok("Request sent");
		}

		[HttpPost("reset-password")]
		public async Task<IActionResult> ResetPassword(ResetPasswordModel input)
		{
			if (!ModelState.IsValid)
			{
				return BadRequest(new { error = "Invalid request" });
			}
			try
			{
				var response = _userService.ResetPassword(input.Email, input.Code, input.NewPassword);
				return Ok(response);
			}
			catch (Exception ex)
			{

				return StatusCode(500, $"{ex.Message}");
			}
			//var user = await _userManager.FindByEmailAsync(input.Email);
			//if (user == null)
			//{
			//	// Don't reveal that the user does not exist  
			//	return BadRequest(new { error = "user doesn't exist" });
			//}

			//var result = await _userManager.ResetPasswordAsync(user, input.Code, input.NewPassword);
			//if (!result.Succeeded)
			//{
			//	return BadRequest(new { error = "Password reset doesn't successful" });
			//}
			//return Ok("Password reset successful");
		}

		

		[HttpGet("test")]
		[Authorize(Policy = "CreateUserPolicy")]
		public IActionResult Test()
		{
			return Ok("Admin access granted");
		}
	}
}
