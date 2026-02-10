using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Network.Application.Common.Contracts;
using Network.Application.Common.Dtos;
using Network.Application.Common.Dtos.Enum;
using Network.Application.Common.Dtos.Response;
using Network.Domain.Entities;
using Network.Infrastructure.IntegrationEvents;
using Network.Infrastructure.IntegrationEvents.Events;
using Network.Persistence;
using Org.BouncyCastle.Crypto;
using Polly;
using Promentum.Shared.Common.Constant;
using Promentum.Shared.Common.Contract;
using Promentum.Shared.Common.Exceptions;
using Promentum.Shared.utility;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Network.Infrastructure.Services
{
    public class UserService : IUserService, IAdvisorService
    {
        private readonly NetworkDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<ConnectService> _logger;
        private readonly ISubscriptionPlanCacheService _subscriptionPlanCacheService;
        private readonly INetworkIntegrationEventService _networkIntegrationEventService;

        public UserService(NetworkDbContext context, IMapper mapper, ILogger<ConnectService> logger,
            ISubscriptionPlanCacheService subscriptionPlanCacheService,
            INetworkIntegrationEventService networkIntegrationEventService)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
            _subscriptionPlanCacheService = subscriptionPlanCacheService;
            _networkIntegrationEventService = networkIntegrationEventService;
        }
        public async Task<PagedResponse<Application.Common.Dtos.UserDto>> SearchUsersAsync(Guid userId, int pageNumber, int pageSize, string? query, SortbyOrder orderType, SearchType searchType)
        {
            try
            {
                _logger.LogInformation("Searching users from database");
                var queryableUsers = _context.Users.AsQueryable();
                List<Application.Common.Dtos.UserDto> filteredUsers = new List<Application.Common.Dtos.UserDto>(); // Initialize filteredUsers

                if (searchType == SearchType.community)
                {
                    // Apply filtering based on the query
                    if (!string.IsNullOrEmpty(query))
                    {
                        var lowerQuery = query.ToLower(); // Convert query to lowercase
                        queryableUsers = queryableUsers
                            .Include(x => x.ConnectedUsers)
                            .Include(x => x.SentInvitationRequests)
                            .Include(x => x.ReceivedInvitationRequests)
                            .Where(u => (u.Name.ToLower().Contains(lowerQuery) ||
                                          u.Email == lowerQuery) &&
                                          u.Id != userId &&
                                          !u.IsDeleted);
                    }
                    else
                    {
                        queryableUsers = queryableUsers
                            .Include(x => x.ConnectedUsers)
                            .Include(x => x.SentInvitationRequests)
                            .Include(x => x.ReceivedInvitationRequests)
                            .Where(u => u.Id != userId && !u.IsDeleted);
                    }

                    // Select only the necessary fields and include ConnectedUsers
                    var users = await queryableUsers
                        .Select(u => new
                        {
                            u.Id,
                            u.Name,
                            u.Email,
                            CreatedOn = u.CreatedOn,
                            ConnectedUserIds = u.ConnectedUsers.Select(cu => cu.ConnecetedUserId),
                            InvitedUserIds = u.SentInvitationRequests
                                .Where(x => x.IsAccepted == false)
                                .Select(iu => iu.ReceiverId),
                            InvitationSenderIds = u.ReceivedInvitationRequests
                                .Where(x => x.IsAccepted == false)
                                .Select(iu => iu.SenderId)
                        })
                        .ToListAsync();

                    filteredUsers = users
                         .Where(u => !u.ConnectedUserIds.Contains(userId))
                        .Select(u => new Application.Common.Dtos.UserDto
                        {
                            Id = u.Id,
                            Name = u.Name,
                            Email = u.Email,
                            CreatedOn = u.CreatedOn,
                            Status = u.InvitationSenderIds.Contains(userId) ? UserStatus.Invited : (u.InvitedUserIds.Contains(userId) ? UserStatus.Inviter : UserStatus.NotConnected),
                        })
                        .ToList();
                }
                else if (searchType == SearchType.connections)
                {
                    var user = await _context.Users
                        .Include(x => x.ConnectedUsers)
                        .FirstOrDefaultAsync(u => u.Id == userId);

                    if (user == null)
                    {
                        _logger.LogError("User  not found. {userId}", userId);
                        return null;
                    }

                    var connectedUserIds = user.ConnectedUsers.Select(cu => cu.ConnecetedUserId).ToList();
                    filteredUsers = await _context.Users
                        .Where(u => connectedUserIds.Contains(u.Id) && !u.IsDeleted)
                        .Select(u => new Application.Common.Dtos.UserDto
                        {
                            Id = u.Id,
                            Name = u.Name,
                            Email = u.Email,
                            CreatedOn = u.CreatedOn
                        })
                        .ToListAsync();

                    if (!string.IsNullOrEmpty(query))
                    {
                        var lowerQuery = query.ToLower(); // Convert query to lowercase
                        filteredUsers = filteredUsers
                            .Where(u => (u.Name.ToLower().Contains(lowerQuery) ||
                                          u.Email.ToLower().Contains(lowerQuery)))
                            .ToList();
                    }

                    filteredUsers = filteredUsers
                        .Select(u => new Application.Common.Dtos.UserDto
                        {
                            Id = u.Id,
                            Name = u.Name,
                            Email = u.Email,
                            CreatedOn = u.CreatedOn
                        })
                        .ToList();
                }

                // Exclude SuperAdmin users from results (based on subscription plans)
                var subscriptionPlansTask = _subscriptionPlanCacheService.GetAllSubscriptionPlansAsync();
                var userSubscriptionsTask = _subscriptionPlanCacheService.GetAllUserSubscriptionsAsync();
                await Task.WhenAll(subscriptionPlansTask, userSubscriptionsTask);

                var subscriptionPlans = await subscriptionPlansTask;
                var userSubscriptions = await userSubscriptionsTask;

                var superAdminPlanIds = subscriptionPlans
                    .Where(p => p.Name == UserRoles.SuperAdmin)
                    .Select(p => p.Id)
                    .ToHashSet();

                if (superAdminPlanIds.Any())
                {
                    var superAdminUserIds = userSubscriptions
                        .Where(us => superAdminPlanIds.Contains(us.PlanId))
                        .Select(us => us.UserId)
                        .ToHashSet();

                    filteredUsers = filteredUsers
                        .Where(u => !superAdminUserIds.Contains(u.Id))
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

                var result = _mapper.Map<IEnumerable<Application.Common.Dtos.UserDto>>(pagedUsers);

                return new PagedResponse<Application.Common.Dtos.UserDto>(result, pageNumber, pageSize, totalRecords);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while searching users: {ex.Message}");
                throw new ApiException(ResponseMessages.ErrorSearchUser, 500);
            }
        }
        public async Task<NetworkPagedResponse<Application.Common.Dtos.UserDto>> GetConnectedUsersAsync(Guid userId, int pageNumber, int pageSize, string? query)
        {
            try
            {
                var connectedUsersQuery = _context.Users
                    .Where(u => u.Id == userId)
                    .SelectMany(u => u.ConnectedUsers)
                    .Select(c => new
                    {
                        ConnectedUser = c.ConnectedUser,
                        LastConversation = _context.Messages
                            .Where(m => (m.SenderId == userId && m.ReceiverId == c.ConnecetedUserId) ||
                                        (m.SenderId == c.ConnecetedUserId && m.ReceiverId == userId))
                            .OrderByDescending(m => m.CreatedAt)
                            .Select(m => new { SenderId = m.SenderId, LastConversationTime = m.CreatedAt, LastConversationMessage = m.MessageText })
                            .FirstOrDefault(), // Last conversation time
                        UnreadMessageCount = _context.Messages
                            .Where(m => 
                                        (m.SenderId == c.ConnecetedUserId && m.ReceiverId == userId && !m.IsRead)).Count()
                    });

                // Apply query filter if the query is not null or empty
                if (!string.IsNullOrEmpty(query))
                {
                    query = query.ToLower();
                    connectedUsersQuery = connectedUsersQuery
                        .Where(c => c.ConnectedUser.Name.ToLower().Contains(query) || c.ConnectedUser.Email.ToLower().Contains(query));
                }

                var connectedUsers = await connectedUsersQuery
                    .OrderByDescending(c => c.LastConversation.LastConversationTime)
                    .Select(c => new Application.Common.Dtos.UserDto
                    {
                        Id = c.ConnectedUser.Id,
                        Name = c.ConnectedUser.Name,
                        Email = c.ConnectedUser.Email,
                        LastMessageSenderId = c.LastConversation != null ? c.LastConversation.SenderId : null,
                        LastMessage = c.LastConversation.LastConversationMessage,
                        LastConversationTime = c.LastConversation.LastConversationTime,
                        UnreadMessageCount = c.UnreadMessageCount
                    })
                    .ToListAsync();

                var totalRecords = connectedUsers.Count;
                var pagedUsers = connectedUsers.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList();
                var unreadMessageCount = connectedUsers.Sum(x => x.UnreadMessageCount);

                return new NetworkPagedResponse<Application.Common.Dtos.UserDto>(pagedUsers.OrderByDescending(x => x.LastConversationTime), pageNumber, pageSize, totalRecords, unreadMessageCount);
            }
            catch (Exception ex)
            {
                // Handle exception appropriately
                throw;
            }
        }

        // overloading

        public async Task<IEnumerable<Application.Common.Dtos.UserDto>> GetConnectedUsersAsync(Guid userId)
        {
            try
            {
                var connectedUsersQuery = _context.Users
                    .Where(u => u.Id == userId)
                    .SelectMany(u => u.ConnectedUsers)
                    .Select(c => new
                    {
                        ConnectedUser = c.ConnectedUser,
                        LastConversation = _context.Messages
                            .Where(m => (m.SenderId == userId && m.ReceiverId == c.ConnecetedUserId) ||
                                        (m.SenderId == c.ConnecetedUserId && m.ReceiverId == userId))
                            .OrderByDescending(m => m.CreatedAt)
                            .Select(m => new { SenderId = m.SenderId, LastConversationTime = m.CreatedAt, LastConversationMessage = m.MessageText })
                            .FirstOrDefault(), // Last conversation time
                        UnreadMessageCount = _context.Messages
                            .Where(m => (m.SenderId == userId && m.ReceiverId == c.ConnecetedUserId && !m.IsRead) ||
                                        (m.SenderId == c.ConnecetedUserId && m.ReceiverId == userId && !m.IsRead)).Count()
                    });

                

                var connectedUsers = await connectedUsersQuery
                    .OrderByDescending(c => c.LastConversation.LastConversationTime)
                    .Select(c => new Application.Common.Dtos.UserDto
                    {
                        Id = c.ConnectedUser.Id,
                        Name = c.ConnectedUser.Name,
                        Email = c.ConnectedUser.Email,
                        LastMessageSenderId = c.LastConversation != null ? c.LastConversation.SenderId : null,
                        LastMessage = c.LastConversation.LastConversationMessage,
                        LastConversationTime = c.LastConversation.LastConversationTime,
                        UnreadMessageCount = c.UnreadMessageCount
                    })
                    .ToListAsync();

                var totalRecords = connectedUsers.Count;
                var unreadMessageCount = connectedUsers.Sum(x => x.UnreadMessageCount);

                return connectedUsers.OrderByDescending(x => x.LastConversationTime);
            }
            catch (Exception ex)
            {
                // Handle exception appropriately
                throw;
            }
        }
        public async Task<PagedResponse<Application.Common.Dtos.UserDto>> GetUsersAsync(int pageNumber, int pageSize)
        {
            try
            {
                _logger.LogInformation("Getting users from database");
                var users = await _context.Users.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
                var totalRecords = await _context.Users.CountAsync();
                var result = _mapper.Map<IEnumerable<Application.Common.Dtos.UserDto>>(users);

                return new PagedResponse<Application.Common.Dtos.UserDto>(result, pageNumber, pageSize, totalRecords);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while getting users: {ex.Message}");
                throw new ApiException(ResponseMessages.ErrorGetUser, 500);
            }
        }

        public async Task<UserStatus> UserConnectionStatus(Guid currentUserId, Guid userId)
        {
            try
            {
                _logger.LogInformation("Checking user connection status.");

                var result = await _context.InvitationRequests
                    .FirstOrDefaultAsync(u =>
                        (u.SenderId == userId && u.ReceiverId == currentUserId) ||
                        (u.SenderId == currentUserId && u.ReceiverId == userId));

                return result switch
                {
                    null => UserStatus.NotConnected,
                    { IsAccepted: true } => UserStatus.Connected,
                    { SenderId: var sender, ReceiverId: var receiver } when sender == currentUserId && receiver == userId => UserStatus.Invited,
                    { SenderId: var sender, ReceiverId: var receiver } when receiver == currentUserId && sender == userId => UserStatus.Inviter,
                    _ => UserStatus.NotConnected
                };
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while checking user connection status: {ex.Message}");
                throw new ApiException(ResponseMessages.ErrorSearchUser, 500);
            }
        }

        public async Task<bool> AssignAdvisorAsync(Guid userId, Guid advisorId)
        {
            try
            {
                _logger.LogInformation($"Going to assign advisor {advisorId} to user {userId}");

                var user = await _context.Users.FindAsync(userId);
                if (user == null)
                    throw new KeyNotFoundException("User not found.");

                var advisor = await _context.Users
                    .FirstOrDefaultAsync(u => u.Id == advisorId);

                if (advisor == null)
                    throw new InvalidOperationException("Advisor not found or not an advisor.");

                user.AdvisorId = advisorId;
                if (await _context.SaveChangesAsync() > 0)
                {
                    _logger.LogInformation($"Going create event to assign advisor {advisorId} to user {userId}");

                    AdvisorAssignedEvent @event = new AdvisorAssignedEvent(userId.ToString(), advisorId.ToString());
                    await _networkIntegrationEventService.SaveEventAndNetworkContextChangesAsync(@event);

                    await _networkIntegrationEventService.PublishThroughEventBusAsync(@event);
                }
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> RevokeAdvisorAsync(Guid userId)
        {
            try
            {
                _logger.LogInformation($"Going revoke advisor to user {userId}");

                var user = await _context.Users.FindAsync(userId);
                if (user == null)
                    throw new KeyNotFoundException("User not found.");

                if (user.AdvisorId == null)
                    throw new InvalidOperationException("User does not have an assigned advisor.");

                user.AdvisorId = null;

                if (await _context.SaveChangesAsync() > 0)
                {
                    AdvisorRevokedEvent @event = new AdvisorRevokedEvent(userId.ToString());
                    await _networkIntegrationEventService.SaveEventAndNetworkContextChangesAsync(@event);

                    await _networkIntegrationEventService.PublishThroughEventBusAsync(@event);
                }
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error: {ex.Message}");
                throw;
            }
            
        }

        public async Task<NetworkPagedResponse<Application.Common.Dtos.UserDto>> GetAdvisorAssignedUsersAsync(Guid userId, int pageNumber, int pageSize, string? query)
        {
            try
            {
                var connectedUsersQuery = _context.Users
                    .Where(u => u.AdvisorId == userId)
                    .Select(c => new
                    {
                        ConnectedUser = c,
                        LastConversation = _context.Messages
                            .Where(m => (m.SenderId == c.Id && m.ReceiverId == userId) ||
                                        (m.SenderId == userId && m.ReceiverId == c.Id))
                            .OrderByDescending(m => m.CreatedAt)
                            .Select(m => new { SenderId = m.SenderId, LastConversationTime = m.CreatedAt, LastConversationMessage = m.MessageText })
                            .FirstOrDefault(), // Last conversation time
                        UnreadMessageCount = _context.Messages
                            .Where(m => (m.SenderId == c.Id && m.ReceiverId == userId && !m.IsRead) ||
                                        (m.SenderId == userId && m.ReceiverId == c.Id && !m.IsRead)).Count()
                    });

                // Apply query filter if the query is not null or empty
                if (!string.IsNullOrEmpty(query))
                {
                    query = query.ToLower();
                    connectedUsersQuery = connectedUsersQuery
                        .Where(c => c.ConnectedUser.Name.ToLower().Contains(query) || c.ConnectedUser.Email.ToLower().Contains(query));
                }

                var connectedUsers = await connectedUsersQuery
                    .OrderByDescending(c => c.LastConversation.LastConversationTime)
                    .Select(c => new Application.Common.Dtos.UserDto
                    {
                        Id = c.ConnectedUser.Id,
                        Name = c.ConnectedUser.Name,
                        Email = c.ConnectedUser.Email,
                        LastMessageSenderId = c.LastConversation != null ? c.LastConversation.SenderId : null,
                        LastMessage = c.LastConversation.LastConversationMessage,
                        LastConversationTime = c.LastConversation.LastConversationTime,
                        UnreadMessageCount = c.UnreadMessageCount
                    })
                    .ToListAsync();

                var totalRecords = connectedUsers.Count;
                var pagedUsers = connectedUsers.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList();
                var unreadMessageCount = connectedUsers.Sum(x => x.UnreadMessageCount);

                return new NetworkPagedResponse<Application.Common.Dtos.UserDto>(pagedUsers.OrderByDescending(x => x.LastConversationTime), pageNumber, pageSize, totalRecords, unreadMessageCount);
            }
            catch (Exception ex)
            {
                // Handle exception appropriately
                throw;
            }
        }

        public async Task<IEnumerable<Application.Common.Dtos.UserDto>> GetUncontactedUsersAsync(Guid userId, int pageNumber = 1, int pageSize = 2)
        {
            // Resolve admin/advisor user IDs from cache once (avoids N+1 and full table materialization)
            var subscriptionPlansTask = _subscriptionPlanCacheService.GetAllSubscriptionPlansAsync();
            var userSubscriptionsTask = _subscriptionPlanCacheService.GetAllUserSubscriptionsAsync();
            await Task.WhenAll(subscriptionPlansTask, userSubscriptionsTask);

            var subscriptionPlans = await subscriptionPlansTask;
            var userSubscriptions = await userSubscriptionsTask;

            var adminOrAdvisorPlanIds = subscriptionPlans
                .Where(p => p.Name == UserRoles.SuperAdmin || p.Name == UserRoles.Advisor)
                .Select(p => p.Id)
                .ToHashSet();

            var adminOrAdvisorUserIds = userSubscriptions
                .Where(us => adminOrAdvisorPlanIds.Contains(us.PlanId))
                .Select(us => us.UserId)
                .ToHashSet();

            // Single query: contacted = anyone with message, invitation, or connect involving userId
            var contactedUserIdsQuery =
                _context.Messages
                    .Where(m => m.SenderId == userId || m.ReceiverId == userId)
                    .Select(m => m.SenderId == userId ? m.ReceiverId : m.SenderId)
                .Union(
                    _context.InvitationRequests
                        .Where(m => m.SenderId == userId || m.ReceiverId == userId)
                        .Select(m => m.SenderId == userId ? m.ReceiverId : m.SenderId)
                )
                .Union(
                    _context.Connects
                        .Where(c => c.UserId == userId || c.ConnecetedUserId == userId)
                        .Select(c => c.UserId == userId ? c.ConnecetedUserId : c.UserId)
                );

            var uncontactedUsers = await _context.Users
                .Where(u => u.Id != userId
                    && !contactedUserIdsQuery.Contains(u.Id)
                    && !adminOrAdvisorUserIds.Contains(u.Id))
                .OrderBy(_ => EF.Functions.Random())
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(u => new Application.Common.Dtos.UserDto
                {
                    Id = u.Id,
                    Name = u.Name,
                    Email = u.Email
                })
                .ToListAsync();

            return uncontactedUsers;
        }

        public async Task<List<Application.Common.Dtos.UserDto>> GetUncontactedAdvisorUsersAsync(Guid advisorId)
        {
            try
            {
                var uncontactedUsers = await _context.Users
                    .Where(u => u.AdvisorId == advisorId &&
                                !_context.Messages.Any(m => (m.SenderId == u.Id && m.ReceiverId == advisorId) ||
                                                            (m.SenderId == advisorId && m.ReceiverId == u.Id)))
                    .Select(u => new Application.Common.Dtos.UserDto
                    {
                        Id = u.Id,
                        Name = u.Name,
                        Email = u.Email
                    })
                    .ToListAsync();

                return uncontactedUsers;
            }
            catch (Exception ex)
            {
                // Log the exception properly in real-world scenarios
                throw;
            }
        }


        public async Task<PagedResponse<Application.Common.Dtos.UserDto>> GetAssignedUsersBasedOnSubscriptionAsync(Guid userId, int pageNumber, int pageSize, string? query, SubscriptionType subscriptionType)
        {
            try
            {
                var connectedUsersQuery = _context.Users
                    .Where(u => u.AdvisorId == userId)
                    .Select(c => new
                    {
                        ConnectedUser = c,
                        LastConversation = _context.Messages
                            .Where(m => (m.SenderId == c.Id && m.ReceiverId == userId) ||
                                        (m.SenderId == userId && m.ReceiverId == c.Id))
                            .OrderByDescending(m => m.CreatedAt)
                            .Select(m => new { SenderId = m.SenderId, LastConversationTime = m.CreatedAt, LastConversationMessage = m.MessageText })
                            .FirstOrDefault(), // Last conversation time
                        UnreadMessageCount = _context.Messages
                            .Where(m => (m.SenderId == c.Id && m.ReceiverId == userId && !m.IsRead) ||
                                        (m.SenderId == userId && m.ReceiverId == c.Id && !m.IsRead)).Count()
                    });

                // Apply query filter if the query is not null or empty
                if (!string.IsNullOrEmpty(query))
                {
                    query = query.ToLower();
                    connectedUsersQuery = connectedUsersQuery
                        .Where(c => c.ConnectedUser.Name.ToLower().Contains(query) || c.ConnectedUser.Email.ToLower().Contains(query));
                }

                var connectedUsers = await connectedUsersQuery
                    .OrderByDescending(c => c.LastConversation.LastConversationTime)
                    .Select(c => new Application.Common.Dtos.UserDto
                    {
                        Id = c.ConnectedUser.Id,
                        Name = c.ConnectedUser.Name,
                        Email = c.ConnectedUser.Email,
                        LastMessageSenderId = c.LastConversation != null ? c.LastConversation.SenderId : null,
                        LastMessage = c.LastConversation.LastConversationMessage,
                        LastConversationTime = c.LastConversation.LastConversationTime,
                        UnreadMessageCount = c.UnreadMessageCount
                    })
                    .ToListAsync();

                // Filter users based on subscription type
                var filteredUsers = new List<Application.Common.Dtos.UserDto>();
                foreach (var user in connectedUsers)
                {
                    if (subscriptionType == await _subscriptionPlanCacheService.GetSubscription(user.Id))
                    {
                        filteredUsers.Add(user);
                    }
                }

                int totalRecords = filteredUsers.Count;
                var pagedUsers = filteredUsers.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList();

                return new PagedResponse<Application.Common.Dtos.UserDto>(
                    pagedUsers.OrderByDescending(x => x.LastConversationTime), pageNumber, pageSize, totalRecords);
            }
            catch (Exception ex)
            {
                // Handle exception appropriately
                throw;
            }
        }

        public async Task<IEnumerable<Application.Common.Dtos.UserDto>> GetAdvisorsAsync()
        {
            var subscriptionPlansTask = _subscriptionPlanCacheService.GetAllSubscriptionPlansAsync();
            var userSubscriptionsTask = _subscriptionPlanCacheService.GetAllUserSubscriptionsAsync();
            await Task.WhenAll(subscriptionPlansTask, userSubscriptionsTask);

            var subscriptionPlans = await subscriptionPlansTask;
            var userSubscriptions = await userSubscriptionsTask;

            var advisorPlanIds = subscriptionPlans
                .Where(p => p.Name == UserRoles.Advisor)
                .Select(p => p.Id)
                .ToHashSet();

            var advisorUserIds = userSubscriptions
                .Where(us => advisorPlanIds.Contains(us.PlanId))
                .Select(us => us.UserId)
                .ToHashSet();

            if (advisorUserIds.Count == 0)
                return new List<Application.Common.Dtos.UserDto>();

            var advisors = await _context.Users
                .Where(u => advisorUserIds.Contains(u.Id))
                .OrderBy(u => u.Name)
                .Select(u => new Application.Common.Dtos.UserDto
                {
                    Id = u.Id,
                    Name = u.Name,
                    Email = u.Email
                })
                .ToListAsync();

            return advisors;
        }
    }
}
