using AutoMapper;
using Identity.Application.Common;
using Identity.Application.Common.Contracts;
using Identity.Application.Common.Handlers;
using Identity.Application.Common.Models;
using Identity.Application.Common.Models.Response;
using Identity.Domain.Entities;
using Identity.Infrastructure.IntegrationEvents;
using Identity.Infrastructure.IntegrationEvents.Events;
using Identity.Persistence;
using Identity.Persistence.Seeds;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Configuration.UserSecrets;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.VisualBasic;
using MimeKit.Encodings;
using Newtonsoft.Json;
using Polly;
using Promentum.Shared.Common.Constant;
using Promentum.Shared.Common.Contract;
using Promentum.Shared.Common.Exceptions;
using Promentum.Shared.Settings;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Identity.Infrastructure.Services
{
    public class UserService : IUserService
    {
        private readonly IMapper _mapper;
        private readonly ApplicationDbContext _context;
        private readonly IRedisCache _redisCache;
        private readonly ILogger<UserService> _logger;
        private readonly IJwtHandlerService _jwtHandlerService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly ApplicationUrlSettings _applicationUrlSettings;
        private readonly IIdentityIntegrationEventService _identityIntegrationEventService;
        private readonly IConfiguration _configuration;
        public UserService(
            IMapper mapper,
            ApplicationDbContext applicationDbContext,
            ILogger<UserService> logger,
            IJwtHandlerService jwtHandlerService,
            UserManager<ApplicationUser> userManager,
            RoleManager<ApplicationRole> roleManager,
            IOptions<ApplicationUrlSettings> applicationUrlSettings,
            IIdentityIntegrationEventService identityIntegrationEventService,
            IRedisCache redis,
            IConfiguration configuration)
        {
            _mapper = mapper;
            _context = applicationDbContext;
            _logger = logger;
            _jwtHandlerService = jwtHandlerService;
            _userManager = userManager;
            _roleManager = roleManager;
            _redisCache = redis;
            _configuration = configuration;
            _applicationUrlSettings = applicationUrlSettings.Value;
            _identityIntegrationEventService = identityIntegrationEventService;
        }
        public async Task<GenericResponse<LoginResult>> Login(string email, string password, bool rememberMe = false)
        {
            try
            {
                var user = await _userManager.FindByEmailAsync(email);
                if (user == null || !await _userManager.CheckPasswordAsync(user, password))
                    throw new ApiException("Invalid Email or Password.");

                // Generate a unique session ID and store it in Redis with user information
                var sessionId = Guid.NewGuid().ToString();
                await _redisCache.StringSetAsync(sessionId, user.Id.ToString());

                var jwt = await _jwtHandlerService.GetTokenAsync(user, sessionId, rememberMe);

                if (jwt != null && jwt.RefreshToken != null)
                {
                    var resutl = await AddOrUpdateRefreshTokenAsync(user.Id, jwt.RefreshToken);
                }
                return new GenericResponse<LoginResult>()
                {
                    Data = new LoginResult
                    {
                        AccessToken = jwt.AccessToken,
                        RefreshToken = jwt.RefreshToken.TokenString
                    },
                    Succeeded = true,
                    StatusCode = StatusCodes.Status200OK,
                    Message = "Login successful",
                };
            }
            catch (Exception ex)
            {
                throw;
            }

        }

        public async Task<GenericResponse<LoginResult>> Register(RegisterModel request)
        {
            try
            {
                using var transaction = await _context.Database.BeginTransactionAsync();

                var user = new ApplicationUser
                {
                    UserName = request.Email,
                    Email = request.Email,
                    Name = request.Name,
                    IsActive = true,
                    CreateAt = DateTime.UtcNow,
                    ModifiedAt = DateTime.UtcNow,
                    PhoneNumber = string.Empty
                };
                var userExists = await _userManager.FindByEmailAsync(request.Email);

                if (userExists != null)
                {
                    throw new AlreadyExistsException("Email address already in use");
                }
                var result = await _userManager.CreateAsync(user, request.Password);
                if (!result.Succeeded)
                {
                    await transaction.RollbackAsync();
                    throw new ApiException(result.Errors.Select(x => x.Description).ToList().ToString());
                }

                var role = Promentum.Shared.Common.Constant.UserRoles.GetUserRoleBasedOnSelectedPlan(request.Plan);

                if(role is null)
                {
                    throw new ApiException("Role doesn't exist.", 404);
                }

                result = await _userManager.AddToRoleAsync(user, role);
                if (!result.Succeeded)
                    await transaction.RollbackAsync();

                var permissions = _jwtHandlerService.GetPermissionsForRole(role);
                foreach (var permission in permissions)
                {
                    await _userManager.AddClaimAsync(user, new Claim(nameof(Constant.Permission), permission));
                }

                var userOnboardEvent = new IdentityUserOnboardedIntegrationEvent(user.Id.ToString(), user.Email, user.Name, role);

                await _identityIntegrationEventService.SaveEventAndIdentityContextChangesAsync(userOnboardEvent);

                await _identityIntegrationEventService.PublishThroughEventBusAsync(userOnboardEvent);

                var emailContent = await GenerateConfirmEmail(user.Email, EmailTemplateType.OnBoardGreetings);

                //var welcomeGreetingEvent = new IdentityUserWelcomeGreetingIntegrationEvent(user.Id.ToString(), user.Email, emailContent);

                //await _identityIntegrationEventService.SaveEventAndIdentityContextChangesAsync(welcomeGreetingEvent);

                //await _identityIntegrationEventService.PublishThroughEventBusAsync(welcomeGreetingEvent);

                //await transaction.CommitAsync();

                // Generate a unique session ID and store it in Redis with user information
                var sessionId = Guid.NewGuid().ToString();
                await _redisCache.StringSetAsync(sessionId, user.Id.ToString());

                var jwt = await _jwtHandlerService.GetTokenAsync(user, sessionId);

                if (jwt != null && jwt.RefreshToken != null)
                {
                    await AddOrUpdateRefreshTokenAsync(user.Id, jwt.RefreshToken);
                }

                return new GenericResponse<LoginResult>()
                {
                    Data = new LoginResult
                    {
                        AccessToken = jwt.AccessToken,
                        RefreshToken = jwt.RefreshToken.TokenString
                    },
                    Succeeded = true,
                    StatusCode = StatusCodes.Status200OK,
                    Message = "User registered successful",
                };
            }
            catch (Exception ex)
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

            var existingRefreshToken = await _context.RefreshTokens.FirstOrDefaultAsync(x => x.Token == request.RefreshToken && x.Revoked != null);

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
                var sessionId = Guid.NewGuid().ToString();
                var jwtResult = new JwtAuthResult();
                var validToken = await _context.RefreshTokens.FirstOrDefaultAsync(x => x.Token == request.RefreshToken && x.Revoked == null && x.Expires > DateTime.UtcNow);

                if (validToken != null)
                {
                    // Infer rememberMe from refresh token expiry: if expiry is ~30 days, it was a remember me session
                    var tokenLifetime = (validToken.Expires.Value - validToken.Created).TotalDays;
                    bool rememberMe = tokenLifetime >= 29; // 30 days for remember me vs 15 days for regular
                    
                    jwtResult = await _jwtHandlerService.Refresh(validToken.UserId.ToString(), request.AccessToken, sessionId, rememberMe);
                }
                else
                {
                    return new GenericResponse<LoginResult>()
                    {
                        Data = null,
                        Succeeded = false,
                        StatusCode = StatusCodes.Status403Forbidden,
                        Message = "refresh token expired.",
                    };
                }
                // Generate a unique session ID and store it in Redis with user information



                if (jwtResult != null && jwtResult.RefreshToken != null)
                {
                    await AddOrUpdateRefreshTokenAsync(validToken.UserId, jwtResult.RefreshToken);
                }
                await _redisCache.StringSetAsync(sessionId, validToken.UserId.ToString());
                return new GenericResponse<LoginResult>()
                {
                    Data = new LoginResult
                    {
                        AccessToken = jwtResult.AccessToken,
                        RefreshToken = jwtResult.RefreshToken.TokenString
                    },
                    Succeeded = true,
                    StatusCode = StatusCodes.Status200OK,
                    Message = "User token generated",
                };
            }
            catch (SecurityTokenException ex)
            {
                throw new ApiException(ex.Message);
            }
        }
        public async Task<string> GenerateConfirmEmail(string email, EmailTemplateType type)
        {
            try
            {
                var user = await _userManager.FindByEmailAsync(email);
                if (user == null)
                    throw new ApiException("User not found");

                var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);

                //code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));

                var emailTemplate = await GenerateEmail(user, code, _applicationUrlSettings.ClientApplication, type);

                return emailTemplate.ToString();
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

                return new GenericResponse<string>("Email confirmed successfully") { StatusCode = StatusCodes.Status200OK, Succeeded = true };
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
                if (user == null)
                {
                    // Don't reveal that the user does not exist or is not confirmed  
                    return new GenericResponse<string>(userEmail) { StatusCode = StatusCodes.Status200OK, Succeeded = true, Message = "Invalid request! user not found." };
                }

                // For more information on how to enable account confirmation and password reset please  
                // visit https://go.microsoft.com/fwlink/?LinkID=532713  

                var code = await _userManager.GeneratePasswordResetTokenAsync(user);
                code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));

                var emailTemplate = await GenerateEmail(user, code, _applicationUrlSettings.ClientApplication, EmailTemplateType.ForgotPassword);

                var forgotPasswordEvent = new IdentityUserForgotPasswordIntegrationEvent(user.Id.ToString(), user.Email, emailTemplate);

                await _identityIntegrationEventService.SaveEventAndIdentityContextChangesAsync(forgotPasswordEvent);

                await _identityIntegrationEventService.PublishThroughEventBusAsync(forgotPasswordEvent);

                return new GenericResponse<string>("Email sent") { StatusCode = StatusCodes.Status200OK, Succeeded = true };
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
                code = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(code));
                var result = await _userManager.ResetPasswordAsync(user, code, password);
                if (!result.Succeeded)
                {
                    new GenericResponse<string> { Message = "Password reset doesn't complete.", StatusCode = StatusCodes.Status500InternalServerError, Succeeded = false };
                }
                return new GenericResponse<string> { Message = "Password reset complete", StatusCode = StatusCodes.Status200OK, Succeeded = true };
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public Task<bool> IsUserActive(string userName)
        {
            throw new NotImplementedException();
        }
        public async Task<bool> IsUserExist(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user != null)
            {
                return true;

            }
            else
                return false;

        }

        public async Task Logout(string sessionId)
        {
            await _redisCache.KeyDeleteAsync(sessionId);
        }

        public async Task<PagedResponse<UserDto>> GetAllAdvisorsAsync(int pageNumber, int pageSize)
        {
            try
            {
                _logger.LogInformation("Going to get all advisor in application.");

                // First, retrieve the role entity for "Advisor"
                var advisorRole = await _roleManager.FindByNameAsync(Promentum.Shared.Common.Constant.UserRoles.Advisor);
                if (advisorRole is null)
                {
                    throw new ApiException(ResponseMessages.UserNotFound, 404);
                }

                // Use EF Core to join the Users and UserRoles tables
                var users = await (from user in _userManager.Users
                                      join userRole in _context.UserRoles on user.Id equals userRole.UserId
                                      where userRole.RoleId == advisorRole.Id
                                      select user).ToListAsync();


                var totalRecords = users.Count;
                var pagedUsers = users.Skip((pageNumber - 1) * pageSize).Take(pageSize);

                if (pagedUsers.Any())
                {
                    return new PagedResponse<UserDto>(_mapper.Map<IEnumerable<UserDto>>(pagedUsers), pageNumber, pageSize, totalRecords);
                }
                else
                {
                    return new PagedResponse<UserDto>(Enumerable.Empty<UserDto>(), pageNumber, pageSize, totalRecords);
                }
                
            }
            catch(Exception ex)
            {
                _logger.LogError($"Error: {ex.Message}");
                throw;
            }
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

        #region private methods
        private async Task<bool> AddOrUpdateRefreshTokenAsync(Guid userId, RefreshToken refreshToken)
        {
            if (userId == Guid.Empty)
                return false;
            var validUserRefreshToken = await _context.RefreshTokens.FirstOrDefaultAsync(x => x.UserId == userId && x.Revoked == null);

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
                if (validUserRefreshToken.Expires > DateTime.UtcNow)
                {
                    validUserRefreshToken.Token = refreshToken.TokenString;
                    validUserRefreshToken.Created = DateTime.UtcNow;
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
                _context.Entry(validUserRefreshToken).State = EntityState.Modified;
            }
            return await _context.SaveChangesAsync() > 0 ? true : false;
        }
        private IEnumerable<string> GetApplicationRoles()
        {
            var rolesPolicies = Permission.GetRoles();

            return rolesPolicies != null
                ? rolesPolicies.Select(x => x.Key).ToList()
                : Enumerable.Empty<string>();
            //var rolesPolicies = RolesPolicies.GetRoles();

            //return rolesPolicies != null
            //	? rolesPolicies.Select(x => x.Key).ToList()
            //	: Enumerable.Empty<string>();
        }
        private async Task<string> GenerateEmail(ApplicationUser user, string code, string origin, EmailTemplateType tempalteType)
        {
            try
            {
                string emailTemplate = string.Empty;

                switch (tempalteType)
                {
                    case EmailTemplateType.OnBoardGreetings:
                        using (var sr = new StreamReader($"{Path.GetDirectoryName(Assembly.GetEntryAssembly()?.Location)}//Common//EmailTemplates//RegistrationTemplate.txt"))
                        {
                            var returnUrl = new Uri($"{_applicationUrlSettings.ClientApplication}{AngularClientConstants.EmailConfirmedReturnUrl}");
                            string route = "account/confirmEmail";
                            var enpointUri = new Uri(string.Concat($"{origin}/", route));
                            var verificationUri = QueryHelpers.AddQueryString(enpointUri.ToString(), "userId", user.Id.ToString());
                            verificationUri = QueryHelpers.AddQueryString(verificationUri, "code", code);
                            verificationUri = QueryHelpers.AddQueryString(verificationUri, "returnUrl", returnUrl.AbsoluteUri);
                            emailTemplate = sr.ReadToEnd();
                            emailTemplate = emailTemplate.Replace("{{Name}}", user.Name);
                            emailTemplate = emailTemplate.Replace("{{registrationConfirmationUrl}}", verificationUri);
                        }

                        break;
                    case EmailTemplateType.VerifyEmailAddress:
                        using (var sr = new StreamReader($"{Path.GetDirectoryName(Assembly.GetEntryAssembly()?.Location)}//Common//EmailTemplates//RegistrationTemplate.txt"))
                        {
                            var returnUrl = new Uri($"{_applicationUrlSettings.ClientApplication}{AngularClientConstants.EmailConfirmedReturnUrl}");
                            string route = "account/confirmEmail";
                            var enpointUri = new Uri(string.Concat($"{origin}/", route));
                            var verificationUri = QueryHelpers.AddQueryString(enpointUri.ToString(), "userId", user.Id.ToString());
                            verificationUri = QueryHelpers.AddQueryString(verificationUri, "code", code);
                            verificationUri = QueryHelpers.AddQueryString(verificationUri, "returnUrl", returnUrl.AbsoluteUri);
                            emailTemplate = sr.ReadToEnd();
                            emailTemplate = emailTemplate.Replace("{{Name}}", user.Name);
                            emailTemplate = emailTemplate.Replace("{{registrationConfirmationUrl}}", verificationUri);
                        }
                        break;
                    case EmailTemplateType.ForgotPassword:
                        using (var sr = new StreamReader($"{Path.GetDirectoryName(Assembly.GetEntryAssembly()?.Location)}//Common//EmailTemplates//ForgotPasswordTemplate.txt"))
                        {
                            var returnUrl = new Uri($"{_applicationUrlSettings.ClientApplication}{AngularClientConstants.ResetPasswordUrl}");
                            var resetPasswordUri = QueryHelpers.AddQueryString(returnUrl.ToString(), "userEmail", user.Email);
                            resetPasswordUri = QueryHelpers.AddQueryString(resetPasswordUri, "userCode", code);
                            emailTemplate = sr.ReadToEnd();

                            // Updating Template
                            emailTemplate = emailTemplate.Replace("{{resetPasswordUrl}}", resetPasswordUri);
                        }
                        break;
                }
                // Updating Template

                return emailTemplate;
            }
            catch (Exception ex)
            {
                _logger.LogError("Something went wrong during the generation of email", ex);
                throw;
            }
        }
        #endregion

    }
}
