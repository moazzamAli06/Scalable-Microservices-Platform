using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Promentum.Shared.Common.Contract;
using Promentum.Shared.utility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Application.Common.Contracts;
using UserManagement.Infrastructure.IntegrationEvents;
using UserManagement.Infrastructure.IntegrationEvents.EventHandling;
using UserManagement.Infrastructure.Services;

namespace UserManagement.Infrastructure.Extensions
{
	public static class ConfigureServices
	{
		public static IServiceCollection ConfigureService(this IServiceCollection services)
		{
			services.AddScoped<IInterestService, InterestService>();
            services.AddScoped<IUserService, UserService>();
            services.AddHttpClient<ICvrService, CvrService>();
            services.AddScoped<IAssociatedUserService, AssociatedUserService>();
            services.AddScoped<IBroadcastMessageService, BroadcastMessageService>();
            services.AddScoped<ICompanyClaimRequestService, CompanyClaimRequestService>();
            services.AddScoped<ICompanyJoinRequestService, CompanyJoinRequestService>();
            services.AddScoped<IGroupService, GroupService>();
            services.AddScoped<ICategoryService, CategoryService>();
            services.AddScoped<ICompanyCategoryService, CompanyCategoryService>();
            services.AddScoped<IIndustryService, IndustryService>();
            services.AddScoped<ICompanyService, CompanyService>();
            services.AddScoped<IServiceService, ServiceService>();
            services.AddScoped<IUserGroupService, UserGroupService>();
            services.AddScoped<IUserInterestService, UserInterestService>();
            services.AddScoped<IBusinessPartnerRequestService, BusinessPartnerRequestService>();
            services.AddScoped<IStorageManagerService, DigitalOceanSpaceService>();
            services.AddScoped<ICompanyFavouriteService, CompanyFavouriteService>();
            services.AddTransient<IdentityUserOnboardedIntegrationEventHandler>();
            services.AddTransient<AdvisorRevokedIntegrationEventHandler>();
            services.AddTransient<IUserManagementIntegrationEventService, UserManagementIntegrationEventService>();
            //services.AddScoped<IMailManagerService, SmtpService>();
            //services.AddScoped<IUserService, UserService>();
            //services.AddScoped<ICacheManagerService, CacheManagerService>();
            //services.AddScoped<IStorageManagerService, StorageManagerService>();

            //Need to take a look
            //services.AddHostedService<UserDeletionWorkerService>();

            return services;
		}
	}
}
