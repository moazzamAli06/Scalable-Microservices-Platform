using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Network.Application.Common.Contracts;
using Network.Application.Common.Dtos;
using Network.Application.Common.Dtos.Response;
using Network.Domain.Entities;
using Network.Persistence;
using Promentum.Shared.Common.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Network.Infrastructure.Services
{
    public class ConnectService : IConnectService
    {
        private readonly NetworkDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<ConnectService> _logger;

        public ConnectService(NetworkDbContext context, IMapper mapper, ILogger<ConnectService> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ApiResponse<ConnectDto>> GetAllConnectionsByUserIdAsync(Guid userId)
        {
            _logger.LogInformation($"Fetching all connections by userId {userId}.");
            try
            {
                var connections = await _context.Connects.Where(x => x.UserId == userId && x.IsActive == true).ToListAsync();
                if (connections == null) throw new ApiException("connections not found", 404);

                var connectDtos = _mapper.Map<ConnectDto>(connections);

                return new ApiResponse<ConnectDto>(true, "All connects fetched", connectDtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while fetching connections.");
                throw;
            }
        }

        public async Task<ApiResponse<ConnectDto>> GetConnectionByIdAsync(Guid id)
        {
            _logger.LogInformation($"Fetching connection with ID: {id}");
            try
            {
                var connection = await _context.Connects.FindAsync(id);
                if (connection == null) throw new ApiException("connection not found", 404);

                var connectDto = _mapper.Map<ConnectDto>(connection);

                return new ApiResponse<ConnectDto>(true, "All connects fetched", connectDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"An error occurred while fetching the connection with ID: {id}");
                throw;
            }
        }

        public async Task<ApiResponse<bool>> CreateConnectionAsync(ConnectDto connectDto)
        {
            _logger.LogInformation("Creating a new connection.");
            try
            {
                var newConnect = _mapper.Map<Connect>(connectDto);

                if(!_context.Connects.Any(x => x.UserId == connectDto.UserId && x.ConnecetedUserId == connectDto.ConnecetedUserId))
                {
                    _context.Connects.Add(newConnect);
                }
                if (!_context.Connects.Any(x => x.UserId == connectDto.ConnecetedUserId && x.ConnecetedUserId == connectDto.UserId))
                {
                    newConnect.ConnecetedUserId = connectDto.UserId;
                    newConnect.UserId = connectDto.ConnecetedUserId;
                    newConnect.CreatedAt = DateTime.UtcNow;
                    newConnect.IsDeleted = false;
                    newConnect.IsActive = true;
                    _context.Connects.Add(newConnect);
                }

                var result = await _context.SaveChangesAsync() > 0 ? true : false;

                return new ApiResponse<bool>(true, "Connection created succesfully", result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while creating a new connection.");
                throw;
            }
        }

        public async Task<ApiResponse<bool>> UpdateConnectionAsync(ConnectDto connectDto)
        {
            _logger.LogInformation($"Updating connection with senderId: {connectDto.UserId} connectId: {connectDto.ConnecetedUserId}");
            try
            {
                var existingConnect = await _context.Connects.FirstOrDefaultAsync(x => x.UserId == connectDto.UserId && x.ConnecetedUserId == connectDto.ConnecetedUserId); ;
                if (existingConnect == null) throw new ApiException("connection not found", 404);

                _mapper.Map(connectDto, existingConnect);

                _context.Connects.Update(existingConnect);
                var result = await _context.SaveChangesAsync() > 0 ? true : false;

                return new ApiResponse<bool>(true, "Connection updated succesfully", result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"An error occurred while updating the connection with senderId: {connectDto.UserId} connectId: {connectDto.ConnecetedUserId}");
                throw;
            }
        }

        public async Task<ApiResponse<bool>> DeleteConnectionAsync(Guid id)
        {
            _logger.LogInformation($"Deleting connection with ID: {id}");
            try
            {
                var connection = await _context.Connects.FindAsync(id);
                if (connection == null) throw new ApiException("connection not found", 404);

                _context.Connects.Remove(connection);
                var result = await _context.SaveChangesAsync() > 0 ? true : false;

                return new ApiResponse<bool>(true, "Connection deleted", result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"An error occurred while deleting the connection with ID: {id}");
                throw;
            }
        }
    }
}
