using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Application.Common;
using UserManagement.Application.Common.Contracts;
using UserManagement.Application.Common.Models.BroadcastMessage;
using UserManagement.Domain.Entities;
using UserManagement.Persistence;

namespace UserManagement.Infrastructure.Services
{
    public class BroadcastMessageService : IBroadcastMessageService
    {
        private readonly UserManagementDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<BroadcastMessageService> _logger;

        public BroadcastMessageService(UserManagementDbContext context, IMapper mapper, ILogger<BroadcastMessageService> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ApiResponse<Guid>> CreateAsync(BroadcastMessageDto dto)
        {
            try
            {
                var entity = _mapper.Map<BroadcastMessage>(dto);
                entity.CreatedOn = DateTimeOffset.UtcNow;

                await _context.BroadcastMessages.AddAsync(entity);
                await _context.SaveChangesAsync();

                return new ApiResponse<Guid>(true, "Broadcast message created.", entity.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating broadcast message.");
                return new ApiResponse<Guid>(false, "Failed to create broadcast message.", Guid.Empty);
            }
        }

        public async Task<IEnumerable<BroadcastMessageDto>> GetByCompanyIdAsync(Guid companyId)
        {
            var messages = await _context.BroadcastMessages
                .Where(x => x.CompanyId == companyId)
                .OrderByDescending(x => x.CreatedOn)
                .ToListAsync();

            return _mapper.Map<IEnumerable<BroadcastMessageDto>>(messages);
        }

        public async Task<ApiResponse<bool>> DeleteAsync(Guid id)
        {
            var message = await _context.BroadcastMessages.FindAsync(id);
            if (message == null)
            {
                return new ApiResponse<bool>(false, "Broadcast message not found.", false);
            }

            _context.BroadcastMessages.Remove(message);
            await _context.SaveChangesAsync();

            return new ApiResponse<bool>(true, "Broadcast message deleted.", true);
        }
    }

}
