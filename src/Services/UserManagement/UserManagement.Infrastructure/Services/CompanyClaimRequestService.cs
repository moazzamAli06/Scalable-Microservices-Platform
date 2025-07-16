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
    public class CompanyClaimRequestService : ICompanyClaimRequestService
    {
        private readonly UserManagementDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<CompanyClaimRequestService> _logger;

        public CompanyClaimRequestService(UserManagementDbContext context, IMapper mapper, ILogger<CompanyClaimRequestService> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<CompanyClaimRequest> CreateClaimRequestAsync(Guid companyId, Guid requestUserId)
        {
            _logger.LogInformation("Creating claim request for CompanyId: {CompanyId}, UserId: {RequestUserId}", companyId, requestUserId);
            try
            {
                var claimRequest = new CompanyClaimRequest
                {
                    CompanyId = companyId,
                    RequestUserId = requestUserId,
                    Status = ClaimRequestStatus.Pending,
                    CreatedOn = DateTimeOffset.UtcNow
                };

                _context.CompanyClaimRequests.Add(claimRequest);
                await _context.SaveChangesAsync();
                _logger.LogInformation("Successfully created claim request for CompanyId: {CompanyId}, UserId: {RequestUserId}", companyId, requestUserId);
                return claimRequest;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create claim request for CompanyId: {CompanyId}, UserId: {RequestUserId}", companyId, requestUserId);
                throw;
            }
        }

        public async Task<CompanyClaimRequest> GetClaimRequestAsync(Guid companyId, Guid requestUserId)
        {
            _logger.LogInformation("Retrieving claim request for CompanyId: {CompanyId}, UserId: {RequestUserId}", companyId, requestUserId);
            try
            {
                var claimRequest = await _context.CompanyClaimRequests
                    .Include(c => c.Company)
                    .Include(c => c.User)
                    .FirstOrDefaultAsync(c => c.CompanyId == companyId && c.RequestUserId == requestUserId);

                if (claimRequest == null)
                {
                    _logger.LogWarning("Claim request not found for CompanyId: {CompanyId}, UserId: {RequestUserId}", companyId, requestUserId);
                }
                else
                {
                    _logger.LogInformation("Successfully retrieved claim request for CompanyId: {CompanyId}, UserId: {RequestUserId}", companyId, requestUserId);
                }
                return claimRequest;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve claim request for CompanyId: {CompanyId}, UserId: {RequestUserId}", companyId, requestUserId);
                throw;
            }
        }

        public async Task<IEnumerable<CompanyClaimRequest>> GetPendingClaimRequestsAsync()
        {
            _logger.LogInformation("Retrieving all pending claim requests");
            try
            {
                var pendingRequests = await _context.CompanyClaimRequests
                    .Include(c => c.Company)
                    .Include(c => c.User)
                    .Where(c => c.Status == ClaimRequestStatus.Pending)
                    .ToListAsync();

                _logger.LogInformation("Successfully retrieved {Count} pending claim requests", pendingRequests.Count);
                return pendingRequests;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve pending claim requests");
                throw;
            }
        }

        public async Task<IEnumerable<CompanyClaimRequest>> GetPendingClaimRequestsAgainstCompanyIdAsync(Guid companyId)
        {
            _logger.LogInformation("Retrieving all pending claim requests");
            try
            {
                var pendingRequests = await _context.CompanyClaimRequests
                    .Include(c => c.Company)
                    .Include(c => c.User)
                    .Where(c => c.CompanyId == companyId && c.Status == ClaimRequestStatus.Pending)
                    .ToListAsync();

                _logger.LogInformation("Successfully retrieved {Count} pending claim requests", pendingRequests.Count);
                return pendingRequests;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve pending claim requests");
                throw;
            }
        }

        public async Task<bool> UpdateClaimStatusAsync(Guid companyId, Guid requestUserId, ClaimRequestStatus status)
        {
            _logger.LogInformation("Updating claim status for CompanyId: {CompanyId}, UserId: {RequestUserId} to {Status}", companyId, requestUserId, status);
            try
            {
                var claimRequest = await _context.CompanyClaimRequests
                    .FirstOrDefaultAsync(c => c.CompanyId == companyId && c.RequestUserId == requestUserId);

                if (claimRequest == null)
                {
                    _logger.LogWarning("Claim request not found for CompanyId: {CompanyId}, UserId: {RequestUserId}", companyId, requestUserId);
                    return false;
                }

                claimRequest.Status = status;
                await _context.SaveChangesAsync();
                _logger.LogInformation("Successfully updated claim status for CompanyId: {CompanyId}, UserId: {RequestUserId} to {Status}", companyId, requestUserId, status);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to update claim status for CompanyId: {CompanyId}, UserId: {RequestUserId}", companyId, requestUserId);
                throw;
            }
        }

        public async Task<bool> DeleteClaimRequestAsync(Guid companyId, Guid requestUserId)
        {
            _logger.LogInformation("Deleting claim request for CompanyId: {CompanyId}, UserId: {RequestUserId}", companyId, requestUserId);
            try
            {
                var claimRequest = await _context.CompanyClaimRequests
                    .FirstOrDefaultAsync(c => c.CompanyId == companyId && c.RequestUserId == requestUserId);

                if (claimRequest == null)
                {
                    _logger.LogWarning("Claim request not found for CompanyId: {CompanyId}, UserId: {RequestUserId}", companyId, requestUserId);
                    return false;
                }

                _context.CompanyClaimRequests.Remove(claimRequest);
                await _context.SaveChangesAsync();
                _logger.LogInformation("Successfully deleted claim request for CompanyId: {CompanyId}, UserId: {RequestUserId}", companyId, requestUserId);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to delete claim request for CompanyId: {CompanyId}, UserId: {RequestUserId}", companyId, requestUserId);
                throw;
            }
        }
    }

}
