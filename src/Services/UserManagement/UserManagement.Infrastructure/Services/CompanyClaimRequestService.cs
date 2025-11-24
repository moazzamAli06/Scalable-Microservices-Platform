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
	public class CompanyClaimRequestService : ICompanyClaimRequestService
	{
		private readonly UserManagementDbContext _context;
		private readonly IMapper _mapper;
		private readonly ILogger<CompanyClaimRequestService> _logger;
        private readonly IUserManagementIntegrationEventService _userManagementIntegrationEventService;

		public CompanyClaimRequestService(
            UserManagementDbContext context,
            IMapper mapper,
            ILogger<CompanyClaimRequestService> logger,
            IUserManagementIntegrationEventService userManagementIntegrationEventService)
		{
			_context = context;
			_mapper = mapper;
			_logger = logger;
            _userManagementIntegrationEventService = userManagementIntegrationEventService;
		}

		public async Task<PagedResponse<CompanyClaimRequest>> GetClaimRequestsAsync(int pageNumber, int pageSize)
		{
			_logger.LogInformation("Retrieving claim requests");
			try
			{
				var claimRequests = await _context.CompanyClaimRequests.Where(x => x.Status == ClaimRequestStatus.Pending)
                    //.Include(c => c.Company)
                    //.Include(c => c.User)
					.AsNoTracking()
                    .OrderByDescending(c => c.CreatedOn)
					.Skip((pageNumber - 1) * pageSize)
					.Take(pageSize)
					.ToListAsync();

				var count = await _context.CompanyClaimRequests.Where(x => x.Status == ClaimRequestStatus.Pending).CountAsync();
                _logger.LogInformation("Retrieved {Count} claim requests", claimRequests.Count);
				return new PagedResponse<CompanyClaimRequest>(claimRequests, pageNumber, pageSize, count);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Failed to retrieve claim requests");
				throw;
			}
		}

		public async Task<ApiResponse<bool>> CreateClaimRequestAsync(Guid companyId, Guid requestUserId)
		{
			_logger.LogInformation("Creating claim request for CompanyId: {CompanyId}, UserId: {RequestUserId}", companyId, requestUserId);
			try
			{
				// Check if company is already claimed (approved)
				//bool alreadyClaimed = await _context.CompanyClaimRequests
				//	.AnyAsync(c => c.CompanyId == companyId && c.Status == ClaimRequestStatus.Accepted);

				//if (alreadyClaimed)
				//{
				//	return new ApiResponse<bool>(false, "Company is already claimed by another user.", false);
				//}

                // Check if a pending claim already exists
                var existingClaim = await _context.CompanyClaimRequests
                    .FirstOrDefaultAsync(c => c.CompanyId == companyId && c.RequestUserId == requestUserId);

                if (existingClaim != null)
                {
                    if (existingClaim.Status == ClaimRequestStatus.Accepted)
                    {
                        existingClaim.Status = ClaimRequestStatus.Pending;
						existingClaim.CreatedOn = DateTime.UtcNow;
                    }
                    else
                    {
                        _logger.LogWarning($"User {requestUserId} has already requested to claim company {companyId}");
                        return new ApiResponse<bool>(false, "A claim request is already pending for this company.", false);
                    }
                }
                else
                {
                    await _context.CompanyClaimRequests.AddAsync(new Domain.Entities.CompanyClaimRequest
                    {
                        CompanyId = companyId,
                        RequestUserId = requestUserId,
                        Status = ClaimRequestStatus.Pending,
                        CreatedOn = DateTime.UtcNow
                    });
                }
				await _context.SaveChangesAsync();

				_logger.LogInformation("Successfully created claim request for CompanyId: {CompanyId}, UserId: {RequestUserId}", companyId, requestUserId);
				return new ApiResponse<bool>(true, "Claim request created successfully.", true);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Failed to create claim request");
				throw;
			}
		}

		public async Task<IEnumerable<CompanyClaimRequest>> GetPendingClaimRequestsAsync()
		{
			_logger.LogInformation("Retrieving all pending claim requests");
			return await _context.CompanyClaimRequests
				.AsNoTracking()
                .Include(c => c.Company)
				.Include(c => c.User)
				.Where(c => c.Status == ClaimRequestStatus.Pending)
				.ToListAsync();
		}

		public async Task<IEnumerable<CompanyClaimRequest>> GetPendingClaimRequestsAgainstCompanyIdAsync(Guid companyId)
		{
			return await _context.CompanyClaimRequests.AsNoTracking()
				.Include(c => c.Company)
				.Include(c => c.User)
				.Where(c => c.CompanyId == companyId && c.Status == ClaimRequestStatus.Pending)
				.OrderByDescending(c => c.CreatedOn)
                .ToListAsync();
		}

		public async Task<ApiResponse<bool>> UpdateClaimStatusAsync(Guid companyId, Guid requestUserId, ClaimRequestStatus status, Guid actionedByUserId)
		{
			_logger.LogInformation("Admin updating claim status for CompanyId: {CompanyId}, UserId: {UserId} to {Status}", companyId, requestUserId, status);
			try
			{
				var targetRequest = await _context.CompanyClaimRequests
					.FirstOrDefaultAsync(c => c.CompanyId == companyId && c.RequestUserId == requestUserId);

				if (targetRequest == null)
					return new ApiResponse<bool>(false, "Claim request not found.", false);

                if (status == ClaimRequestStatus.Accepted)
				{
					targetRequest.Status = ClaimRequestStatus.Accepted;

					var associatedUser = new AssociatedUser
					{
						UserId = requestUserId,
						CompanyId = companyId,
						AssociatedUserType = AssociatedUserType.Admin,
						CreatedBy = actionedByUserId,
						CreatedOn = DateTimeOffset.UtcNow
					};
					_context.AssociatedUsers.Add(associatedUser);

                    var otherPending = await _context.CompanyClaimRequests
						.Where(c => c.CompanyId == companyId && c.RequestUserId != requestUserId && c.Status == ClaimRequestStatus.Pending)
						.ToListAsync();

					foreach (var other in otherPending)
					{
						_context.CompanyClaimRequests.Remove(other);
                    }

                    var company = await _context.Companies.AsNoTracking().FirstOrDefaultAsync(c => c.Id == companyId);
                    var requestUser = await _context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == requestUserId);
                    var approver = await _context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == actionedByUserId);

                    var @event = new CompanyClaimRequestAcceptedIntegrationEvent(
                        companyId.ToString(),
                        company?.Name ?? string.Empty,
                        requestUserId.ToString(),
                        requestUser?.Name ?? string.Empty,
                        actionedByUserId.ToString(),
                        approver?.Name ?? string.Empty);

                    await _userManagementIntegrationEventService.SaveEventAndIdentityContextChangesAsync(@event);
                    await _userManagementIntegrationEventService.PublishThroughEventBusAsync(@event);
                }
				else
				{
                    _context.CompanyClaimRequests.Remove(targetRequest);
                    await _context.SaveChangesAsync();
                }

				return new ApiResponse<bool>(true, $"Claim status updated to {status}.", true);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Failed to update claim status");
				throw;
			}
		}

		public async Task<bool> DeleteClaimRequestAsync(Guid companyId, Guid requestUserId)
		{
			var claimRequest = await _context.CompanyClaimRequests
				.FirstOrDefaultAsync(c => c.CompanyId == companyId && c.RequestUserId == requestUserId);

			if (claimRequest == null)
				return false;

			_context.CompanyClaimRequests.Remove(claimRequest);
			await _context.SaveChangesAsync();
			return true;
		}

        public async Task<CompanyClaimRequest> GetClaimRequestAsync(Guid companyId, Guid requestUserId)
        {
            _logger.LogInformation("Retrieving claim requests");
            try
            {
                var claimRequest = await _context.CompanyClaimRequests.FirstOrDefaultAsync(x => x.RequestUserId == requestUserId && x.CompanyId == companyId);

                return claimRequest;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve claim requests");
                throw;
            }
        }
    }


}
