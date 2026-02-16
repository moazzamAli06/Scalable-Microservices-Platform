using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Promentum.Shared.Common.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Application.Common;
using UserManagement.Application.Common.Contracts;
using UserManagement.Application.Common.Models.AssociatedUser;
using UserManagement.Domain.Entities;
using UserManagement.Infrastructure.IntegrationEvents;
using UserManagement.Infrastructure.IntegrationEvents.Events;
using UserManagement.Persistence;

namespace UserManagement.Infrastructure.Services
{
	public class CompanyJoinRequestService : ICompanyJoinRequestService
    {
		private readonly UserManagementDbContext _context;
		private readonly IMapper _mapper;
		private readonly ILogger<CompanyJoinRequestService> _logger;
        private readonly IUserManagementIntegrationEventService _userManagementIntegrationEventService;

		public CompanyJoinRequestService(
            UserManagementDbContext context,
            IMapper mapper,
            ILogger<CompanyJoinRequestService> logger,
            IUserManagementIntegrationEventService userManagementIntegrationEventService)
		{
			_context = context;
			_mapper = mapper;
			_logger = logger;
            _userManagementIntegrationEventService = userManagementIntegrationEventService;
		}

		public async Task<PagedResponse<CompanyJoinRequest>> GetJoinRequestsAsync(int pageNumber, int pageSize)
		{
			_logger.LogInformation("Retrieving Join requests");
			try
			{
				var JoinRequests = await _context.CompanyJoinRequests.Where(x => x.Status == JoinRequestStatus.Pending)
                    //.Include(c => c.Company)
                    //.Include(c => c.User)
                    .OrderByDescending(c => c.CreatedOn)
					.Skip((pageNumber - 1) * pageSize)
					.Take(pageSize)
					.ToListAsync();

				var count = await _context.CompanyJoinRequests.Where(x => x.Status == JoinRequestStatus.Pending).CountAsync();
                _logger.LogInformation("Retrieved {Count} Join requests", JoinRequests.Count);
				return new PagedResponse<CompanyJoinRequest>(JoinRequests, pageNumber, pageSize, count);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Failed to retrieve Join requests");
				throw;
			}
		}

		public async Task<ApiResponse<bool>> CreateJoinRequestAsync(Guid companyId, Guid requestUserId)
		{
			_logger.LogInformation("Creating Join request for CompanyId: {CompanyId}, UserId: {RequestUserId}", companyId, requestUserId);
			try
			{
				// Check if company is already Joined (approved)
				var joinRequest = await _context.CompanyJoinRequests
					.FirstOrDefaultAsync(c => c.CompanyId == companyId && c.RequestUserId == requestUserId);

                if (joinRequest != null)
                {
                    if (joinRequest.Status == JoinRequestStatus.Accepted)
                    {
                        joinRequest.Status = JoinRequestStatus.Pending;
                    }
                    else
                    {
                        _logger.LogWarning($"User {requestUserId} has already requested to claim company {companyId}");
                        return new ApiResponse<bool>(false, "A Join request is already pending for this company.", false);
                    }
                }
                else
                {
                    await _context.CompanyJoinRequests.AddAsync(new Domain.Entities.CompanyJoinRequest
                    {
                        CompanyId = companyId,
                        RequestUserId = requestUserId,
                        Status = JoinRequestStatus.Pending,
                        CreatedOn = DateTime.UtcNow
                    });

                    var company = await _context.Companies.AsNoTracking().FirstOrDefaultAsync(c => c.Id == companyId);
                    var requestUser = await _context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == requestUserId);
					var approvers = await _context.AssociatedUsers.AsNoTracking().Where(x => x.CompanyId == companyId && x.AssociatedUserType == AssociatedUserType.Admin && !x.IsDeleted)
						.Join(_context.Users, au => au.UserId, u => u.Id, (au, u) => u)
						.Select(u => new { Id = u.Id, ApproverName = u.Name }).ToListAsync();

                    var @event = new CompanyJoinRequestCreatedIntegrationEvent(
                        companyId.ToString(),
                        company?.Name ?? string.Empty,
                        requestUserId.ToString(),
                        requestUser?.Name ?? string.Empty,
						approvers.Select(a => new ApproverDto(a.Id.ToString(), a.ApproverName))
                        );

                    await _userManagementIntegrationEventService.SaveEventAndIdentityContextChangesAsync(@event);
                    await _userManagementIntegrationEventService.PublishThroughEventBusAsync(@event);
                }
                await _context.SaveChangesAsync();

				_logger.LogInformation("Successfully created Join request for CompanyId: {CompanyId}, UserId: {RequestUserId}", companyId, requestUserId);
				return new ApiResponse<bool>(true, "Join request created successfully.", true);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Failed to create Join request");
				throw;
			}
		}

		public async Task<IEnumerable<CompanyJoinRequest>> GetPendingJoinRequestsAsync()
		{
			_logger.LogInformation("Retrieving all pending Join requests");
			return await _context.CompanyJoinRequests
				.Include(c => c.Company)
				.Include(c => c.User)
				.Where(c => c.Status == JoinRequestStatus.Pending)
				.ToListAsync();
		}

		public async Task<IEnumerable<CompanyJoinRequest>> GetPendingJoinRequestsAgainstCompanyIdAsync(Guid companyId)
		{
			return await _context.CompanyJoinRequests
				.Include(c => c.Company)
				.Include(c => c.User)
				.Where(c => c.CompanyId == companyId && c.Status == JoinRequestStatus.Pending)
				.ToListAsync();
		}

		public async Task<ApiResponse<bool>> UpdateJoinStatusAsync(Guid companyId, Guid requestUserId, JoinRequestStatus status, Guid actionedByUserId)
		{
			_logger.LogInformation("Admin updating Join status for CompanyId: {CompanyId}, UserId: {UserId} to {Status}", companyId, requestUserId, status);
			try
			{
				var targetRequest = await _context.CompanyJoinRequests
					.FirstOrDefaultAsync(c => c.CompanyId == companyId && c.RequestUserId == requestUserId);

				if (targetRequest == null)
					return new ApiResponse<bool>(false, "Join request not found.",false);

                if (status == JoinRequestStatus.Accepted)
				{
					targetRequest.Status = JoinRequestStatus.Accepted;

					var associatedUser = new AssociatedUser
					{
						UserId = requestUserId,
						CompanyId = companyId,
						AssociatedUserType = AssociatedUserType.Member,
						CreatedBy = actionedByUserId,
						CreatedOn = DateTimeOffset.UtcNow
					};
					_context.AssociatedUsers.Add(associatedUser);

                    var company = await _context.Companies.AsNoTracking().FirstOrDefaultAsync(c => c.Id == companyId);
                    var requestUser = await _context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == requestUserId);
                    var approver = await _context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == actionedByUserId);

                    var @event = new CompanyJoinRequestAcceptedIntegrationEvent(
                        companyId.ToString(),
                        company?.Name ?? string.Empty,
                        requestUserId.ToString(),
                        requestUser?.Name ?? string.Empty,
                        actionedByUserId.ToString(),
                        approver?.Name ?? string.Empty);

                    await _userManagementIntegrationEventService.SaveEventAndIdentityContextChangesAsync(@event);
                    await _userManagementIntegrationEventService.PublishThroughEventBusAsync(@event);
                }
				else if (status == JoinRequestStatus.Rejected)
				{
                    var company = await _context.Companies.AsNoTracking().FirstOrDefaultAsync(c => c.Id == companyId);
                    var rejectedByUser = await _context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == actionedByUserId);
                    var companyJoinRejectedEvent = new CompanyJoinRequestRejectedIntegrationEvent(
                        companyId.ToString(),
                        company?.Name ?? string.Empty,
                        requestUserId.ToString(),
                        actionedByUserId.ToString(),
                        rejectedByUser?.Name ?? string.Empty);
                    await _userManagementIntegrationEventService.SaveEventAndIdentityContextChangesAsync(companyJoinRejectedEvent);
                    await _userManagementIntegrationEventService.PublishThroughEventBusAsync(companyJoinRejectedEvent);

                    _context.CompanyJoinRequests.Remove(targetRequest);
                    await _context.SaveChangesAsync();
                }

				return new ApiResponse<bool>(true, $"Join status updated to {status}.",true);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Failed to update Join status");
				throw;
			}
		}

		public async Task<bool> DeleteJoinRequestAsync(Guid companyId, Guid requestUserId)
		{
			var JoinRequest = await _context.CompanyJoinRequests
				.FirstOrDefaultAsync(c => c.CompanyId == companyId && c.RequestUserId == requestUserId);

			if (JoinRequest == null)
				return false;

			_context.CompanyJoinRequests.Remove(JoinRequest);
			await _context.SaveChangesAsync();
			return true;
		}

        public async Task<CompanyJoinRequest> GetJoinRequestAsync(Guid companyId, Guid requestUserId)
        {
            _logger.LogInformation("Retrieving Join requests");
            try
            {
                var JoinRequest = await _context.CompanyJoinRequests.FirstOrDefaultAsync(x => x.RequestUserId == requestUserId && x.CompanyId == companyId);

                return JoinRequest;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve Join requests");
                throw;
            }
        }
    }


}
