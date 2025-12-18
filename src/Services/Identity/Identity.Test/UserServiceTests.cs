using AutoMapper;
using Identity.Application.Common.Contracts;
using Identity.Application.Common.Models;
using Identity.Domain.Entities;
using Identity.Domain.Settings;
using Identity.Infrastructure.IntegrationEvents;
using Identity.Infrastructure.Services;
using Identity.Persistence;
using Identity.Persistence.Seeds;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using Newtonsoft.Json.Linq;
using Promentum.Shared.Common.Contract;
using Promentum.Shared.Common.Exceptions;
using Promentum.Shared.Settings;
using StackExchange.Redis;
using System.Security.Claims;

namespace Identity.Test
{
	public class UserServiceTests
	{
		private readonly Mock<IMapper> _mapperMock;
		private readonly Mock<ApplicationDbContext> _contextMock;
		private readonly Mock<IOptions<JwtSettings>> _jwtSettingsMock;
		private readonly Mock<ILogger<UserService>> _loggerMock;
		private readonly Mock<IJwtHandlerService> _jwtHandlerServiceMock;
		private readonly Mock<IIdentityIntegrationEventService> _identityIntegrationEventService;
		private readonly Mock<UserManager<ApplicationUser>> _userManagerMock;
		private readonly Mock<RoleManager<ApplicationRole>> _roleManagerMock;
        private readonly Mock<IOptions<ApplicationUrlSettings>> _applicationUrlSettingsMock;
        private readonly Mock<IConfiguration> _configurationMock;
		private readonly Mock<IRedisCache> _redisMock;

        private readonly UserService _userService;
		public UserServiceTests()
		{
			var _options = new DbContextOptionsBuilder<ApplicationDbContext>()
			.UseInMemoryDatabase(databaseName: "TestDatabase")
			.Options;
            _configurationMock = new Mock<IConfiguration>();
            _redisMock = new Mock<IRedisCache>();
			_contextMock = new Mock<ApplicationDbContext>(_options);
			_loggerMock = new Mock<ILogger<UserService>>();
			_jwtHandlerServiceMock = new Mock<IJwtHandlerService>();
			_identityIntegrationEventService = new Mock<IIdentityIntegrationEventService>();
            var store = new Mock<IUserStore<ApplicationUser>>();
			_userManagerMock = new Mock<UserManager<ApplicationUser>>(store.Object, null, null, null, null, null, null, null, null);
            _roleManagerMock = new Mock<RoleManager<ApplicationRole>>(store.Object, null, null, null, null, null, null, null, null);

            _mapperMock = new Mock<IMapper>();
			_loggerMock = new Mock<ILogger<UserService>>();
			_jwtSettingsMock = new Mock<IOptions<JwtSettings>>();
			_jwtSettingsMock.Setup(a => a.Value).Returns(new JwtSettings
			{
				AccessTokenExpiryMinutes = 60,
				Audience = [
				  "IdentityApi",
				  "WebSPA",
				  "GateWay",
				  "SubscriptionApi",
				  "ResourcesApi",
				  "NotificationApi"
				],
				Issuer = "https://localhost:44315",
				RefreshTokenExpiryDays = 15,
				SecurityKey = "VH8c5X1iI8Zm+Y4aFDCDCWSyKpOBzBVPtt0rtzCjExCeuE6dEnOPp3guWGGp1ZGipOtK93dS2JhZHv3G"
			});
			_applicationUrlSettingsMock = new Mock<IOptions<ApplicationUrlSettings>>();
			_applicationUrlSettingsMock.Setup(a => a.Value).Returns(new ApplicationUrlSettings { ClientApplication = "http://localhost:4200", IdentityService = "http://localhost:44315" });
			_jwtHandlerServiceMock = new Mock<IJwtHandlerService>();
			_userService = new UserService(
				_mapperMock.Object,
				_contextMock.Object,
				_loggerMock.Object,
				_jwtHandlerServiceMock.Object,
				_userManagerMock.Object,
				_roleManagerMock.Object,
				_applicationUrlSettingsMock.Object,
                _identityIntegrationEventService.Object,
                _redisMock.Object,
                _configurationMock.Object);
		}
		[Fact]
		public async Task Register_WithValidData_ReturnsSuccessResult()
		{
			// Arrange
			var registerModel = new RegisterModel
			{
				Email = "test@example.com",
				Password = "Password123!",
				Name = "TestUser",
			};
			var role = UserRoles.GetUserRoleBasedOnSelectedPlan("Entrepreneur-free");
			_userManagerMock.Setup(x => x.FindByEmailAsync(registerModel.Email)).ReturnsAsync((ApplicationUser)null);
			_userManagerMock.Setup(x => x.CreateAsync(It.IsAny<ApplicationUser>(), registerModel.Password)).ReturnsAsync(IdentityResult.Success);
			_userManagerMock.Setup(x => x.AddToRoleAsync(It.IsAny<ApplicationUser>(), role)).ReturnsAsync(IdentityResult.Success);
			_userManagerMock.Setup(x => x.AddClaimAsync(It.IsAny<ApplicationUser>(), It.IsAny<Claim>())).ReturnsAsync(IdentityResult.Success);

			var jwtToken = new JwtAuthResult
			{
				AccessToken = "access_token",
				RefreshToken = new RefreshToken { TokenString = "refresh_token" }
			};
            var sessionId = Guid.NewGuid().ToString();

            _jwtHandlerServiceMock.Setup(x => x.GetTokenAsync(It.IsAny<ApplicationUser>(), sessionId, false)).ReturnsAsync(jwtToken);

			// Act
			var result = await _userService.Register(registerModel);

			// Assert
			Assert.True(result.Succeeded);
			Assert.Equal("access_token", result.Data.AccessToken);
			Assert.Equal("refresh_token", result.Data.RefreshToken);
			Assert.Equal("User registered successful", result.Message);
		}

		[Fact]
		public async Task Register_WithExistingEmail_ThrowsAlreadyExistsException()
		{
            // Arrange
            var registerModel = new RegisterModel
            {
                Email = "test@example.com",
                Password = "Password123!",
                Name = "TestUser",
            };

            var existingUser = new ApplicationUser { UserName = registerModel.Email, Email = registerModel.Email };

			_userManagerMock.Setup(x => x.FindByEmailAsync(registerModel.Email)).ReturnsAsync(existingUser);

			// Act & Assert
			await Assert.ThrowsAsync<AlreadyExistsException>(() => _userService.Register(registerModel));
		}

		[Fact]
		public async Task Register_WithCreationFailure_ThrowsApiException()
		{
            // Arrange
            var registerModel = new RegisterModel
            {
                Email = "test@example.com",
                Password = "Password123!",
                Name = "TestUser",
            };

            _userManagerMock.Setup(x => x.FindByEmailAsync(registerModel.Email)).ReturnsAsync((ApplicationUser)null);
			_userManagerMock.Setup(x => x.CreateAsync(It.IsAny<ApplicationUser>(), registerModel.Password)).ReturnsAsync(IdentityResult.Failed(new IdentityError { Description = "Creation failed" }));

			// Act & Assert
			await Assert.ThrowsAsync<ApiException>(() => _userService.Register(registerModel));
		}
		[Fact]
		public async Task Login_UserNotFound_ThrowsApiException()
		{
			// Arrange
			string email = "test@example.com";
			string password = "Password123!";
			_userManagerMock.Setup(um => um.FindByNameAsync(email))
				.ReturnsAsync((ApplicationUser)null);

			// Act & Assert
			await Assert.ThrowsAsync<ApiException>(() => _userService.Login(email, password));
		}
		[Fact]
		public async Task Login_InvalidPassword_ThrowsApiException()
		{
			// Arrange
			string email = "test@example.com";
			string password = "Password123!";
			var user = new ApplicationUser { UserName = email };
			_userManagerMock.Setup(um => um.FindByNameAsync(email))
				.ReturnsAsync(user);
			_userManagerMock.Setup(um => um.CheckPasswordAsync(user, password))
				.ReturnsAsync(false);

			// Act & Assert
			await Assert.ThrowsAsync<ApiException>(() => _userService.Login(email, password));
		}
		[Fact]
		public async Task Login_Success_ReturnsGenericResponse()
		{
			// Arrange
			string email = "test@example.com";
			string password = "Password123!";
			var user = new ApplicationUser { UserName = email };
			var jwt = new JwtAuthResult
			{
				AccessToken = "access_token",
				RefreshToken = new RefreshToken
				{
					TokenString = "refresh_token"
				}
			};
			_userManagerMock.Setup(um => um.FindByNameAsync(email))
				.ReturnsAsync(user);
			_userManagerMock.Setup(um => um.CheckPasswordAsync(user, password))
				.ReturnsAsync(true);
            var sessionId = Guid.NewGuid().ToString();
            _jwtHandlerServiceMock.Setup(j => j.GetTokenAsync(user, sessionId, false))
                .ReturnsAsync(jwt);

            // Act
            var result = await _userService.Login(email, password);

			// Assert
			Assert.NotNull(result);
			Assert.True(result.Succeeded);
			Assert.Equal("Login successful", result.Message);
			Assert.Equal("access_token", result.Data.AccessToken);
			Assert.Equal("refresh_token", result.Data.RefreshToken);
		}
	}
}