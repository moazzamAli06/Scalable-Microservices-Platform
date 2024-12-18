using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Network.Application.Common.Contracts;
using Network.Application.Common.Dtos;
using Network.Application.Common.Dtos.Enum;
using Network.Application.Common.Dtos.Response;
using Network.Domain.Entities;
using Network.Persistence;
using Org.BouncyCastle.Crypto;
using Promentum.Shared.Common.Constant;
using Promentum.Shared.Common.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Network.Infrastructure.Services
{
    public class UserService : IUserService
    {
        private readonly NetworkDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<ConnectService> _logger;

        public UserService(NetworkDbContext context, IMapper mapper, ILogger<ConnectService> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }
        public async Task<PagedResponse<UserDto>> SearchUsersAsync(Guid userId, int pageNumber, int pageSize, string? query, SortbyOrder orderType, SearchType searchType)
        {
            try
            {
                _logger.LogInformation("Searching users from database");
                var queryableUsers = _context.Users.AsQueryable();
                var filteredUsers = new List<User>();
                // Apply filtering based on the query
                if (!string.IsNullOrEmpty(query))
                {
                    var lowerQuery = query.ToLower(); // Convert query to lowercase
                    queryableUsers = queryableUsers.Include(x => x.ConnectedUsers)
                        .Where(u => (u.Name.ToLower().Contains(lowerQuery) ||
                                    u.Email.ToLower().Contains(lowerQuery)) && u.Id != userId && u.IsDeleted == false);
                }
                else
                {
                    queryableUsers = queryableUsers.Include(x => x.ConnectedUsers)
                        .Where(u => u.Id != userId && u.IsDeleted == false);
                }
                // Select only the necessary fields and include ConnectedUsers
                var users = await queryableUsers
                    .Select(u => new
                    {
                        u.Id,
                        u.Name,
                        u.Email,
                        CreatedOn = u.CreatedOn,
                        ConnectedUserIds = u.ConnectedUsers != null
                                            ? u.ConnectedUsers.Select(cu => cu.ConnecetedUserId)
                                            : Enumerable.Empty<Guid>(),
                        InvitedUserIds = u.SentInvitationRequests != null
                                            ? u.SentInvitationRequests.Select(iu => iu.SenderId)
                                            : Enumerable.Empty<Guid>()
                    })
                    .ToListAsync();

                // Filter users who are not connected to the specified userId
                if(searchType == SearchType.community)
                {
                    filteredUsers = users
                    .Where(u => !u.ConnectedUserIds.Contains(userId) || !u.InvitedUserIds.Contains(userId))
                    .Select(u => new User
                    {
                        Id = u.Id,
                        Name = u.Name, // Set name to query if available, else keep original
                        Email = u.Email,
                        CreatedOn = u.CreatedOn,
                        ConnectedUsers = new List<Connect>() // Assuming you want to keep this empty
                    })
                    .ToList();
                }
                else if(searchType == SearchType.connections)
                {
                    filteredUsers = users
                    .Where(u => u.ConnectedUserIds.Contains(userId))
                    .Select(u => new User
                    {
                        Id = u.Id,
                        Name = u.Name, // Set name to query if available, else keep original
                        Email = u.Email,
                        CreatedOn = u.CreatedOn,
                        ConnectedUsers = new List<Connect>() // Assuming you want to keep this empty
                    })
                    .ToList();
                }
                

                // Apply ordering
                var orderedUsers = orderType switch
                {
                    SortbyOrder.AlphabeticAsc => filteredUsers.OrderBy(u => u.Name).ToList(),
                    SortbyOrder.AlphabeticDesc => filteredUsers.OrderByDescending(u => u.Name).ToList(),
                    SortbyOrder.RecentlyAdded => filteredUsers.OrderByDescending(u => u.CreatedOn).ToList(),
                    _ => filteredUsers // Default case: No specific ordering
                };

                // Pagination
                var totalRecords = orderedUsers.Count;
                var pagedUsers = orderedUsers.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList();

                var result = _mapper.Map<IEnumerable<UserDto>>(pagedUsers);

                return new PagedResponse<UserDto>(result, pageNumber, pageSize, totalRecords);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while searching users: {ex.Message}");
                throw new ApiException(ResponseMessages.ErrorSearchUser, 500);
            }
        }
        public async Task<PagedResponse<UserDto>> GetUsersAsync(int pageNumber, int pageSize)
        {
            try
            {
                _logger.LogInformation("Getting users from database");
                var users = await _context.Users.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
                var totalRecords = await _context.Users.CountAsync();
                var result = _mapper.Map<IEnumerable<UserDto>>(users);

                return new PagedResponse<UserDto>(result, pageNumber, pageSize, totalRecords);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while getting users: {ex.Message}");
                throw new ApiException(ResponseMessages.ErrorGetUser, 500);
            }
        }
    }
}
