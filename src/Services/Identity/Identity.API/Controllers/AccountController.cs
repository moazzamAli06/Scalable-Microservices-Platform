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
				var respones = await _userService.Login(model.Email, model.Password);
				return Ok(respones);
			}
			catch (Exception)
			{
				return Unauthorized();
			}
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
		}

		[HttpGet("testAdmin")]
		[Authorize(Policy = "create_userPolicy")]
		public IActionResult testAdmin()
		{
			return Ok("Admin access granted");
		}

		[HttpGet("testSimpleUser")]
		[Authorize(Policy = "view_userPolicy")]
		public IActionResult testSimpleUser()
		{
			return Ok("simple user access granted");
		}
	}
}
