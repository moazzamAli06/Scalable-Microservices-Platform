using AutoMapper;
using Microsoft.Extensions.Logging;
using Promentum.Shared.Common.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Application.Common.Contracts;
using UserManagement.Domain.Entities;
using UserManagement.Persistence;
using Microsoft.EntityFrameworkCore;
using AutoMapper.QueryableExtensions;
using UserManagement.Application.Common.Models.User;
using UserManagement.Application.Common;
using UserManagement.Application.Common.Models.Request.BusinessPartner;

namespace UserManagement.Infrastructure.Services
{
    public class BusinessPartnerRequestService : IBusinessPartnerRequestService
    {
        private readonly UserManagementDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<BusinessPartnerRequestService> _logger;

        public BusinessPartnerRequestService(UserManagementDbContext context, IMapper mapper, ILogger<BusinessPartnerRequestService> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ApiResponse<PagedResponse<BusinessPartnerRequestDto>>> GetBusinessPartnerRequestsAsync(int pageNumber, int pageSize)
        {
            try
            {
                _logger.LogInformation("Fetching business partner requests");

                var paginatedList = await _context.BusinessPartnerRequests.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
                var totalRecords = await _context.BusinessPartnerRequests.CountAsync();
                var businessPartnerRequestDtos = _mapper.Map<IEnumerable<BusinessPartnerRequestDto>>(paginatedList);
                return new ApiResponse<PagedResponse<BusinessPartnerRequestDto>>(true, "Business partner requests retrieved successfully",
                    new PagedResponse<BusinessPartnerRequestDto>(businessPartnerRequestDtos, pageNumber, pageSize, totalRecords));
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while fetching business partner requests: {ex.Message}");
                throw new ApiException("Error fetching business partner requests", 500);
            }
        }

        public async Task<ApiResponse<BusinessPartnerRequestDto>> GetBusinessPartnerRequestByIdAsync(Guid id)
        {
            try
            {
                _logger.LogInformation($"Fetching business partner request with ID {id}");

                var businessPartnerRequest = await _context.BusinessPartnerRequests
                    .Include(b => b.User) // Include related User entity if needed
                    .SingleOrDefaultAsync(b => b.Id == id);

                if (businessPartnerRequest == null)
                {
                    _logger.LogWarning($"Business partner request with ID {id} not found");
                    return new ApiResponse<BusinessPartnerRequestDto>(false, "Business partner request not found", null);
                }

                var businessPartnerRequestDto = _mapper.Map<BusinessPartnerRequestDto>(businessPartnerRequest);
                return new ApiResponse<BusinessPartnerRequestDto>(true, "Business partner request retrieved successfully", businessPartnerRequestDto);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while fetching business partner request with ID {id}: {ex.Message}");
                throw new ApiException("Error fetching business partner request", 500);
            }
        }

        public async Task<ApiResponse<BusinessPartnerRequestDto>> CreateBusinessPartnerRequestAsync(BusinessPartnerRequestDto businessPartnerRequestDto)
        {
            try
            {
                _logger.LogInformation("Creating business partner request");

                var businessPartnerRequest = _mapper.Map<BusinessPartnerRequest>(businessPartnerRequestDto);
                _context.BusinessPartnerRequests.Add(businessPartnerRequest);
                await _context.SaveChangesAsync();

                var createdBusinessPartnerRequestDto = _mapper.Map<BusinessPartnerRequestDto>(businessPartnerRequest);
                return new ApiResponse<BusinessPartnerRequestDto>(true, "Business partner request created successfully", createdBusinessPartnerRequestDto);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while creating business partner request: {ex.Message}");
                throw new ApiException("Error creating business partner request", 500);
            }
        }

        public async Task<ApiResponse<BusinessPartnerRequestDto>> UpdateBusinessPartnerRequestAsync(BusinessPartnerRequestDto businessPartnerRequestDto)
        {
            try
            {
                _logger.LogInformation($"Updating business partner request with ID {businessPartnerRequestDto.Id}");

                var businessPartnerRequest = await _context.BusinessPartnerRequests
                    .SingleOrDefaultAsync(b => b.Id == businessPartnerRequestDto.Id);

                if (businessPartnerRequest == null)
                {
                    _logger.LogWarning($"Business partner request with ID {businessPartnerRequestDto.Id} not found");
                    return new ApiResponse<BusinessPartnerRequestDto>(false, "Business partner request not found", null);
                }

                _mapper.Map(businessPartnerRequestDto, businessPartnerRequest);
                await _context.SaveChangesAsync();

                var updatedBusinessPartnerRequestDto = _mapper.Map<BusinessPartnerRequestDto>(businessPartnerRequest);
                return new ApiResponse<BusinessPartnerRequestDto>(true, "Business partner request updated successfully", updatedBusinessPartnerRequestDto);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while updating business partner request with ID {businessPartnerRequestDto.Id}: {ex.Message}");
                throw new ApiException("Error updating business partner request", 500);
            }
        }

        public async Task<ApiResponse<bool>> DeleteBusinessPartnerRequestAsync(Guid id)
        {
            try
            {
                _logger.LogInformation($"Deleting business partner request with ID {id}");

                var businessPartnerRequest = await _context.BusinessPartnerRequests
                    .SingleOrDefaultAsync(b => b.Id == id);

                if (businessPartnerRequest == null)
                {
                    _logger.LogWarning($"Business partner request with ID {id} not found");
                    return new ApiResponse<bool>(false, "Business partner request not found", false);
                }

                _context.BusinessPartnerRequests.Remove(businessPartnerRequest);
                await _context.SaveChangesAsync();

                return new ApiResponse<bool>(true, "Business partner request deleted successfully", true);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while deleting business partner request with ID {id}: {ex.Message}");
                throw new ApiException("Error deleting business partner request", 500);
            }
        }
    }

}
