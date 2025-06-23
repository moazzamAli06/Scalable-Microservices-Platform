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
using UserManagement.Application.Common.Models.Response.Company;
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

        public async Task<PagedResponse<BroadcastMessageDto>> GetByCompanyIdAsync(Guid companyId, int pageNumber, int pageSize)
        {
            var messages = await _context.BroadcastMessages
                .Where(x => x.CompanyId == companyId)
                .Skip((pageNumber - 1) * pageSize).Take(pageSize)
                .OrderByDescending(x => x.CreatedOn)
                .ToListAsync();

            var companies = await _context.Companies.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
            
            var totalRecords = await _context.BroadcastMessages
                .Where(x => x.CompanyId == companyId).CountAsync();

            var messageDtos = _mapper.Map<IEnumerable<BroadcastMessageDto>>(messages);
            
            return new PagedResponse<BroadcastMessageDto>(messageDtos, pageNumber, pageSize, totalRecords);
        }

        public async Task<PagedResponse<BroadcastMessageDto>> GetAllAsync(int pageNumber, int pageSize)
        {
            var messages = await _context.BroadcastMessages
                .Skip((pageNumber - 1) * pageSize).Take(pageSize)
                .OrderByDescending(x => x.CreatedOn)
                .ToListAsync();

            var companies = await _context.Companies.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();

            var totalRecords = await _context.BroadcastMessages.CountAsync();

            var messageDtos = _mapper.Map<IEnumerable<BroadcastMessageDto>>(messages);

            return new PagedResponse<BroadcastMessageDto>(messageDtos, pageNumber, pageSize, totalRecords);
        }

        public async Task<PagedResponse<BroadcastMessageDto>> GetBroadcastMessagesAsync(Guid? companyId, int pageNumber, int pageSize)
        {
            var query = _context.BroadcastMessages.AsQueryable();

            if (companyId.HasValue)
            {
                query = query.Where(x => x.CompanyId == companyId.Value);
            }

            var messages = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .OrderByDescending(x => x.CreatedOn)
                .ToListAsync();

            var totalRecords = await query.CountAsync();

            var messageDtos = _mapper.Map<IEnumerable<BroadcastMessageDto>>(messages);

            return new PagedResponse<BroadcastMessageDto>(messageDtos, pageNumber, pageSize, totalRecords);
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
