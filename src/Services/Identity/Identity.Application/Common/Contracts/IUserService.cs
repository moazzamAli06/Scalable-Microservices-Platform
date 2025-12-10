using Identity.Application.Common.Models;
using Identity.Application.Common.Models.Response;
using Identity.Domain.Entities;
using Microsoft.AspNetCore.Identity.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Identity.Application.Common.Contracts
{
	public interface IUserService
	{
		Task<GenericResponse<LoginResult>> Login(string email, string password, bool rememberMe = false);
		Task<GenericResponse<LoginResult>> Register(RegisterModel request);
        Task<bool> IsUserExist(string email);
        Task<GenericResponse<LoginResult>> RefreshToken(RefreshTokenRequest request);
		Task<GenericResponse<string>> ForgotPassword(string userEmail);
		Task<GenericResponse<string>> ResetPassword(string userEmail, string code, string password);
		Task<string> GenerateConfirmEmail(string email, EmailTemplateType type);

        Task<GenericResponse<string>> ConfirmEmail(string userId, string verificationCode);
		//Task<string> ResendConfirmationEmail(string userEmail);
		//Task<GenericResponse<string>> ResendResetPasswordEmail(string userEmail);
		//Task<bool> IsUserAllowedToLogin(string userName);
		Task<bool> IsUserActive(string userName);
		Task Logout(string sessionId);
		Task<PagedResponse<UserDto>> GetAllAdvisorsAsync(int pageNumber, int pageSize);
        //Task CheckAndDeleteUsers(CancellationToken cancellationToken);
        //Task<string> GetUserEmail(string userId);
    }
}
