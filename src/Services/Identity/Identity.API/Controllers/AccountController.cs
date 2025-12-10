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
using System.Net;
using YamlDotNet.Core.Tokens;
using Promentum.Shared.Common.Exceptions;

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
				var response = await _userService.Register(model);
				return Ok(response);
			}
			catch (Exception)
			{

				throw;
			}
		}

	[HttpPost("login")]
	public async Task<IActionResult> Login([FromBody] LoginModel model)
	{
		if (model == null) return BadRequest("Invalid model");

		try
		{
			var respones = await _userService.Login(model.Email, model.Password, model.RememberMe);
			return Ok(respones);
		}
		catch (Exception)
		{
			return Unauthorized();
		}
	}
        [HttpPost("logout")]
        public async Task<IActionResult> Logout([FromBody] LogoutModel model)
        {
            if (string.IsNullOrEmpty(model.SessionId)) return BadRequest("Invalid session");

            try
            {
                await _userService.Logout(model.SessionId);
                return Ok(new { message = "Logged out successfully" });
            }
            catch (Exception)
            {
                return Unauthorized();
            }
        }
        [HttpPost("refresh-token")]
        public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequest request)
        {
            if (request == null)
                return BadRequest();
            try
            {
                string accessToken = request.AccessToken ?? string.Empty;

                // If no authorization header found, nothing to process further 
                if (string.IsNullOrEmpty(accessToken))
                {
                    throw new ApiException("access token not found");
                }

                if (accessToken.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
                {
                    accessToken = accessToken.Substring("Bearer ".Length).Trim();
                }

                request.AccessToken = !string.IsNullOrEmpty(accessToken) ? accessToken : string.Empty;
                var response = await _userService.RefreshToken(request);
                return Ok(response);
            }
            catch (Exception ex)
            {

                return StatusCode(500, $"{ex.Message}");
            }
        }
        [HttpPost("request-confirm-email")]
		public async Task<IActionResult> RequestConfimrEmail([FromBody] string email)
		{
			if (string.IsNullOrEmpty(email))
			{
				return BadRequest(new { error = "Invalid request" });
			}
			try
			{
				var response = await _userService.GenerateConfirmEmail(email, EmailTemplateType.VerifyEmailAddress);
				return Ok(response);
			}
			catch (Exception ex)
			{

				return StatusCode(500, $"{ex.Message}");
			}
		}
		[HttpGet("confirm-email")]
		public async Task<IActionResult> ConfirmEmail([FromQuery] ConfirmEmailModel model)
		{
			if (model == null) return BadRequest("Invalid model");
			try
			{
				var response = await _userService.ConfirmEmail(model.UserId, model.Code);
				return Ok(response);
			}
			catch (Exception ex)
			{
				return StatusCode(500, $"{ex.Message}");
			}
		}
		[HttpPost("forgot-password")]
		public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequest model)
		{
			if (string.IsNullOrEmpty(model.Email))
			{
				return BadRequest(new { error = "Invalid request" });
			}
			try
			{
				var response = await _userService.ForgotPassword(model.Email);
				return Ok(response);
			}
			catch (Exception ex)
			{
				return StatusCode(500, $"{ex.Message}");
			}
		}

		[HttpPost("reset-password")]
		public async Task<IActionResult> ResetPassword([FromBody]  ResetPasswordModel input)
		{
			if (!ModelState.IsValid)
			{
				return BadRequest(new { error = "Invalid request" });
			}
			try
			{
				var response = await _userService.ResetPassword(input.Email, input.Code, input.NewPassword);
				return Ok(response);
			}
			catch (Exception ex)
			{
				return StatusCode(500, $"{ex.Message}");
			}
		}
	}
}
