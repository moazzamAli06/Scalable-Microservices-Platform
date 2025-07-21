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
    public class AssociatedUserService : IAssociatedUserService
    {
        private readonly UserManagementDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<AssociatedUserService> _logger;

        public AssociatedUserService(UserManagementDbContext context, IMapper mapper, ILogger<AssociatedUserService> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }
 
        public async Task<ApiResponse<bool>> AddAssociatedUserAsync(AssociatedUserDto dto)
        {
            try
            {
                // Optional: check for existing association
                var exists = await _context.AssociatedUsers
                    .AnyAsync(x => x.UserId == dto.UserId && x.CompanyId == dto.CompanyId && !x.IsDeleted);

                if (exists)
                {
                    return new ApiResponse<bool>(false, "User is already associated with the company.", false);
                }

                var entity = _mapper.Map<AssociatedUser>(dto);
                entity.CreatedOn = DateTimeOffset.UtcNow;

                await _context.AssociatedUsers.AddAsync(entity);
                await _context.SaveChangesAsync();

                return new ApiResponse<bool>(true, "User associated successfully.", true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to associate user.");
                throw new ApiException("Error while associating user.", 500);
            }
        }

        public async Task<IEnumerable<AssociatedUserDto>> GetCompanyUsersAsync(Guid companyId)
        {
            var users = await _context.AssociatedUsers
                .Where(x => x.CompanyId == companyId && !x.IsDeleted)
                .ToListAsync();

            return _mapper.Map<IEnumerable<AssociatedUserDto>>(users);
        }
    }

}
