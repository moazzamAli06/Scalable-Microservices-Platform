using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Network.Application.Common.Contracts;
using Network.Application.Common.Dtos;
using Network.Application.Common.Dtos.Response;
using Network.Domain.Entities;
using Network.Infrastructure.IntegrationEvents;
using Network.Infrastructure.IntegrationEvents.Events;
using Network.Persistence;
using Promentum.Shared.Common.Constant;
using Promentum.Shared.Common.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Network.Infrastructure.Services
{
    public class InvitationRequestService : IInvitationRequestService
    {
        private readonly NetworkDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<InvitationRequestService> _logger;
        private readonly INetworkIntegrationEventService _networkIntegrationEventService;

        public InvitationRequestService(NetworkDbContext context,
            IMapper mapper,
            ILogger<InvitationRequestService> logger,
            INetworkIntegrationEventService networkIntegrationEventService)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
            _networkIntegrationEventService = networkIntegrationEventService;
        }

        public async Task<ApiResponse<List<InvitationRequestDto>>> GetAllInvitationRequestsByUserIdAsync(Guid userId)
        {
            _logger.LogInformation($"Fetching all invitation requests for userId {userId}");
            try
            {
                var invitations = await _context.InvitationRequests.Where(x => x.ReceiverId == userId && x.IsAccepted == false).OrderByDescending(x => x.RequestDate).ToListAsync();
                if (invitations == null) throw new ApiException("Message not found", 404);

                var invitationDtos = _mapper.Map<List<InvitationRequestDto>>(invitations);
                return new ApiResponse<List<InvitationRequestDto>>(true, "invitations retrieved successfully", invitationDtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while fetching invitation requests.");
                throw new ApiException("Error getting invitation requests", 500);
            }
        }

        public async Task<InvitationRequestDto> GetInvitationRequestByIdAsync(Guid id)
        {
            _logger.LogInformation($"Fetching invitation request with ID: {id}");
            try
            {
                var invitation = await _context.InvitationRequests.FindAsync(id);
                if (invitation == null) return null;

                return _mapper.Map<InvitationRequestDto>(invitation);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"An error occurred while fetching the invitation request with ID: {id}");
                throw;
            }
        }

        public async Task<ApiResponse<InvitationRequestDto>> CreateInvitationRequestAsync(InvitationRequestDto invitationRequestDto)
        {
            _logger.LogInformation("Creating a new invitation request.");
            try
            {
                invitationRequestDto.IsAccepted = false;

                if (await _context.InvitationRequests.AnyAsync(x => x.SenderId == invitationRequestDto.SenderId && x.ReceiverId == invitationRequestDto.ReceiverId))
                {
                    return new ApiResponse<InvitationRequestDto>(false, "Invitation already sent.", invitationRequestDto);
                }

                var newInvitation = new InvitationRequest
                {
                    SenderId = invitationRequestDto.SenderId,
                    ReceiverId = invitationRequestDto.ReceiverId,
                    IsAccepted = false,
                    RequestDate = DateTime.UtcNow,
                };

                if (newInvitation == null) throw new ApiException("Invitation not found", 404);

                await _context.InvitationRequests.AddAsync(newInvitation);
                await _context.SaveChangesAsync();
                var response = _mapper.Map<InvitationRequestDto>(newInvitation);

                var receiver = await _context.Users.FindAsync(invitationRequestDto.ReceiverId);

                var sender = await _context.Users.FindAsync(invitationRequestDto.SenderId);

                var inviationSentIntegrationEvent = new InvitationSentIntegrationEvent(invitationRequestDto.SenderId.ToString(), 
                    invitationRequestDto.ReceiverId.ToString(), sender.Name , receiver.Email ?? null, NetworkConstant.InvitationSent);

                await _networkIntegrationEventService.SaveEventAndNetworkContextChangesAsync(inviationSentIntegrationEvent);

                await _networkIntegrationEventService.PublishThroughEventBusAsync(inviationSentIntegrationEvent);

                return new ApiResponse<InvitationRequestDto>(true, "Invitation sent successfully", response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while creating a new invitation request.");
                throw new ApiException("Error sending invitation requests", 500);
            }
        }

        public async Task<ApiResponse<bool>> UpdateInvitationRequestAsync(Guid userId, InvitationRequestDto invitationRequestDto)
        {
            _logger.LogInformation(string.Format(NetworkConstant.UpdatingInvitationRequest, invitationRequestDto.SenderId));
            try
            {
                var existingInvitation = await _context.InvitationRequests.FirstOrDefaultAsync(x => x.SenderId == invitationRequestDto.SenderId && x.ReceiverId == invitationRequestDto.ReceiverId);
                if (existingInvitation == null) throw new ApiException(NetworkConstant.InvitationNotFound, 404);

                if(userId != existingInvitation.ReceiverId)
                    throw new ApiException("Error accepting invitation requests: User not allowed to accept this request", 500);

                if (!existingInvitation.IsAccepted && invitationRequestDto.IsAccepted)
                {
                    existingInvitation.IsAccepted = invitationRequestDto.IsAccepted;
                    await _context.SaveChangesAsync();
                }
                else if (!existingInvitation.IsAccepted && !invitationRequestDto.IsAccepted)
                {
                    // Receiver explicitly declined the invitation
                    var receiver = await _context.Users.FindAsync(existingInvitation.ReceiverId);
                    var invitationRejectedEvent = new InvitationRejectedIntegrationEvent(
                        existingInvitation.SenderId.ToString(),
                        receiver?.Name ?? string.Empty,
                        existingInvitation.ReceiverId.ToString(),
                        NetworkConstant.InvitationRejected);
                    await _networkIntegrationEventService.SaveEventAndNetworkContextChangesAsync(invitationRejectedEvent);
                    await _networkIntegrationEventService.PublishThroughEventBusAsync(invitationRejectedEvent);
                }
                if (existingInvitation.IsAccepted == true)
                {
                    await _context.Connects.AddAsync(
                        new Connect
                        {
                            UserId = invitationRequestDto.ReceiverId,
                            ConnecetedUserId = invitationRequestDto.SenderId,
                            IsActive = true,
                            IsDeleted = false,
                            CreatedAt = DateTime.UtcNow
                        });
                    await _context.Connects.AddAsync(
                        new Connect
                        {
                            UserId = invitationRequestDto.SenderId,
                            ConnecetedUserId = invitationRequestDto.ReceiverId,
                            IsActive = true,
                            IsDeleted = false,
                            CreatedAt = DateTime.UtcNow
                        });

                    var user = await _context.Users.FindAsync(userId);

                    var inviationAcceptedIntegrationEvent = new InvitationAcceptedIntegrationEvent(invitationRequestDto.ReceiverId.ToString(),
                        user.Name ?? null,
                        invitationRequestDto.SenderId.ToString(),
                        NetworkConstant.InvitationAccepted);

                    await _networkIntegrationEventService.SaveEventAndNetworkContextChangesAsync(inviationAcceptedIntegrationEvent);

                    await _networkIntegrationEventService.PublishThroughEventBusAsync(inviationAcceptedIntegrationEvent);
                }

                //_mapper.Map(invitationRequestDto, existingInvitation);

                _context.InvitationRequests.Update(existingInvitation);
                var response = await _context.SaveChangesAsync() > 0 ? true : false;

                return new ApiResponse<bool>(true, NetworkConstant.InvitationUpdatedSuccessfully, response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, string.Format(NetworkConstant.ErrorUpdatingInvitationRequest, invitationRequestDto.SenderId));
                throw;
            }
        }

        public async Task<ApiResponse<bool>> DeleteInvitationRequestAsync(Guid userId, Guid senderId)
        {
            _logger.LogInformation(string.Format(NetworkConstant.DeletingInvitationRequest, senderId));
            try
            {
                var existingInvitation = await _context.InvitationRequests.FirstOrDefaultAsync(x => x.SenderId == senderId && x.ReceiverId == userId);
                if (existingInvitation == null) throw new ApiException(NetworkConstant.InvitationNotFound, 404);

                if (userId != existingInvitation.ReceiverId)
                    throw new ApiException("Error accepting invitation requests: User not allowed to accept this request", 500);

                var receiver = await _context.Users.FindAsync(userId);
                var invitationRejectedEvent = new InvitationRejectedIntegrationEvent(
                    existingInvitation.SenderId.ToString(),
                    receiver?.Name ?? string.Empty,
                    existingInvitation.ReceiverId.ToString(),
                    NetworkConstant.InvitationRejected);
                await _networkIntegrationEventService.SaveEventAndNetworkContextChangesAsync(invitationRejectedEvent);
                await _networkIntegrationEventService.PublishThroughEventBusAsync(invitationRejectedEvent);

                _context.InvitationRequests.Remove(existingInvitation);
                var response = await _context.SaveChangesAsync() > 0 ? true : false;

                return new ApiResponse<bool>(true, "Invitation deleted successfully", response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"An error occurred while deleting the invitation request with userID: {userId}");
                throw;
            }
        }
    }
}
