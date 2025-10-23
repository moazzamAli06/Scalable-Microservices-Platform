using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Polly.Caching;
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
using UserManagement.Persistence;

namespace UserManagement.Infrastructure.Services
{
	public class CompanyJoinRequestService : ICompanyJoinRequestService
    {
		private readonly UserManagementDbContext _context;
		private readonly IMapper _mapper;
		private readonly ILogger<CompanyJoinRequestService> _logger;

		public CompanyJoinRequestService(UserManagementDbContext context, IMapper mapper, ILogger<CompanyJoinRequestService> logger)
		{
			_context = context;
			_mapper = mapper;
			_logger = logger;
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

		public async Task<(bool Success, string Message, CompanyJoinRequest? Request)> CreateJoinRequestAsync(Guid companyId, Guid requestUserId)
		{
			_logger.LogInformation("Creating Join request for CompanyId: {CompanyId}, UserId: {RequestUserId}", companyId, requestUserId);
			try
			{
				// Check if company is already Joined (approved)
				bool alreadyJoined = await _context.CompanyJoinRequests
					.AnyAsync(c => c.CompanyId == companyId && c.Status == JoinRequestStatus.Accepted);

				if (alreadyJoined)
				{
					return (false, "Company is already Joined by another user.", null);
				}

				// Check if a pending Join already exists
				bool pendingExists = await _context.CompanyJoinRequests
					.AnyAsync(c => c.CompanyId == companyId && c.Status == JoinRequestStatus.Pending);

				if (pendingExists)
				{
					return (false, "A Join request is already pending for this company.", null);
				}

				var JoinRequest = new CompanyJoinRequest
				{
					CompanyId = companyId,
					RequestUserId = requestUserId,
					Status = JoinRequestStatus.Pending,
					CreatedOn = DateTimeOffset.UtcNow
				};

				_context.CompanyJoinRequests.Add(JoinRequest);
				await _context.SaveChangesAsync();

				_logger.LogInformation("Successfully created Join request for CompanyId: {CompanyId}, UserId: {RequestUserId}", companyId, requestUserId);
				return (true, "Join request created successfully.", JoinRequest);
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

		public async Task<(bool Success, string Message)> UpdateJoinStatusAsync(Guid companyId, Guid requestUserId, JoinRequestStatus status)
		{
			_logger.LogInformation("Admin updating Join status for CompanyId: {CompanyId}, UserId: {UserId} to {Status}", companyId, requestUserId, status);
			try
			{
				var targetRequest = await _context.CompanyJoinRequests
					.FirstOrDefaultAsync(c => c.CompanyId == companyId && c.RequestUserId == requestUserId);

				if (targetRequest == null)
					return (false, "Join request not found.");

				if (status == JoinRequestStatus.Accepted)
				{
					// Approve the selected request
					targetRequest.Status = JoinRequestStatus.Accepted;

                    // Create associated user record
					var associatedUser = new AssociatedUser
					{
						UserId = requestUserId,
						CompanyId = companyId,
						AssociatedUserType = AssociatedUserType.Admin,
						CreatedBy = requestUserId,
						CreatedOn = DateTimeOffset.UtcNow
					};
					_context.AssociatedUsers.Add(associatedUser);

				}
				else
				{
                    _context.CompanyJoinRequests.Remove(targetRequest);

                }

				await _context.SaveChangesAsync();
				return (true, $"Join status updated to {status}.");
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
