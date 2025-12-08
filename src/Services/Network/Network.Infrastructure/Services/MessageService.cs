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
using System.Threading.Tasks;

namespace Network.Infrastructure.Services
{
    public class MessageService : IMessageService
    {
        private readonly NetworkDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<MessageService> _logger;
        private readonly NetworkService _networkService;
        private readonly INetworkIntegrationEventService _networkIntegrationEventService;

        public MessageService(NetworkDbContext context, 
            IMapper mapper, 
            ILogger<MessageService> logger, 
            NetworkService networkService, 
            INetworkIntegrationEventService networkIntegrationEventService)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
            _networkService = networkService;
            _networkIntegrationEventService = networkIntegrationEventService;
        }

        public async Task<PagedResponse<MessageDto>> GetAllMessagesAsync(Guid userId, Guid senderId, int pageNumber, int pageSize)
        {
            _logger.LogInformation("Fetching all messages sent by {SenderId}.", senderId);
            try
            {
                var query = _context.Messages.Where(x => (x.ReceiverId == userId && x.SenderId == senderId) ||
                            (x.ReceiverId == senderId && x.SenderId == userId)).OrderByDescending(x => x.CreatedAt);
                var totalRecords = await query.CountAsync();
                var messages = await query.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
                await MarkReadAllMessagesAsync(userId, senderId);
                var messageDtos = _mapper.Map<IEnumerable<MessageDto>>(messages).ToList();
                
                // Messages sent by the current user should always show as read (sender has already seen their own message)
                foreach (var messageDto in messageDtos)
                {
                    if (messageDto.SenderId == userId)
                    {
                        messageDto.IsRead = true;
                    }
                }
               
                return new PagedResponse<MessageDto>(messageDtos, pageNumber, pageSize, totalRecords);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while fetching messages.");
                throw new ApiException("Error retrieving messages", 500);
            }
        }

        public async Task<IEnumerable<MessageDto>> GetAllMessagesAsync()
        {
            _logger.LogInformation("Fetching all messages.");
            try
            {
                var messages = await _context.Messages.ToListAsync();
                return _mapper.Map<IEnumerable<MessageDto>>(messages);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while fetching messages.");
                throw new ApiException("Error retrieving messages", 500);
            }
        }

        public async Task<ApiResponse<MessageDto>> GetMessageByIdAsync(Guid id)
        {
            _logger.LogInformation("Fetching message with ID: {MessageId}", id);
            try
            {
                var message = await _context.Messages.FindAsync(id);
                if (message == null)
                {
                    _logger.LogWarning("Message with ID: {MessageId} not found.", id);
                    throw new ApiException("Message not found", 404);
                }

                var messageDto = _mapper.Map<MessageDto>(message);
                return new ApiResponse<MessageDto>(true, "Message retrieved successfully", messageDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while fetching the message with ID: {MessageId}", id);
                throw new ApiException("Error retrieving message", 500);
            }
        }

        public async Task<ApiResponse<bool>> SendMessageAsync(MessageDto messageDto)
        {
            _logger.LogInformation("Sending a new message.");
            try
            {
                var newMessage = _mapper.Map<Message>(messageDto);

                _context.Messages.Add(newMessage);
                var result = await _context.SaveChangesAsync() > 0;

                if (result)
                {
                    messageDto.Id = newMessage.Id;
                    await _networkService.SendMessageAsync(messageDto.ReceiverId.ToString(), messageDto);

                    var sender = await _context.Users.FindAsync(messageDto.SenderId);

                    var messageSentIntegrationEvent = new MessageSentIntegrationEvent(messageDto.SenderId.ToString(),
                    messageDto.ReceiverId.ToString(), sender.Name, sender.Email ?? null, NetworkConstant.MessageSent);

                    await _networkIntegrationEventService.SaveEventAndNetworkContextChangesAsync(messageSentIntegrationEvent);

                    await _networkIntegrationEventService.PublishThroughEventBusAsync(messageSentIntegrationEvent);
                }

                return new ApiResponse<bool>(result, "Message sent successfully", result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while sending a message.");
                throw new ApiException("Error sending messages", 500);
            }
        }

        public async Task<ApiResponse<bool>> UpdateMessageAsync(MessageDto messageDto)
        {
            _logger.LogInformation("Updating message with ID: {MessageId}", messageDto.Id);
            try
            {
                var existingMessage = await _context.Messages.FindAsync(messageDto.Id);
                if (existingMessage == null)
                {
                    _logger.LogWarning("Message with ID: {MessageId} not found.", messageDto.Id);
                    throw new ApiException("Message not found", 404);
                }

                _mapper.Map(messageDto, existingMessage);
                _context.Messages.Update(existingMessage);
                var result = await _context.SaveChangesAsync() > 0;

                return new ApiResponse<bool>(result, "Message updated successfully", result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while updating the message with ID: {MessageId}", messageDto.Id);
                throw new ApiException("Error updating messages", 500);
            }
        }

        public async Task<ApiResponse<bool>> DeleteMessageAsync(Guid id)
        {
            _logger.LogInformation("Deleting message with ID: {MessageId}", id);
            try
            {
                var message = await _context.Messages.FindAsync(id);
                if (message == null)
                {
                    _logger.LogWarning("Message with ID: {MessageId} not found.", id);
                    throw new ApiException("Message not found", 404);
                }

                _context.Messages.Remove(message);
                var result = await _context.SaveChangesAsync() > 0;

                return new ApiResponse<bool>(result, "Message deleted successfully", result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while deleting the message with ID: {MessageId}", id);
                throw new ApiException("Error deleting messages", 500);
            }
        }

        public async Task<ApiResponse<bool>> MarkMessageAsReadAsync(Guid id)
        {
            _logger.LogInformation("Marking message with ID: {MessageId} as read", id);
            try
            {
                var message = await _context.Messages.FindAsync(id);
                if (message == null)
                {
                    _logger.LogWarning("Message with ID: {MessageId} not found.", id);
                    throw new ApiException("Message not found", 404);
                }

                message.IsRead = true;
                _context.Messages.Update(message);
                var result = await _context.SaveChangesAsync() > 0;

                _logger.LogInformation("Message with ID: {MessageId} marked as read successfully.", id);
                return new ApiResponse<bool>(result, "Message marked as read successfully", result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while marking the message with ID: {MessageId} as read.", id);
                throw new ApiException("Error marking message as read", 500);
            }
        }

        private async Task<bool> MarkReadAllMessagesAsync(Guid userId, Guid senderId)
        {
            try
            {
                // Only mark messages as read where userId is the receiver (not the sender)
                // This ensures that only received messages are marked as read, not messages sent by the user
                var messages = await _context.Messages.Where(x => 
                    x.ReceiverId == userId && 
                    x.SenderId == senderId && 
                    !x.IsRead).ToListAsync();

                foreach(var item in messages)
                {
                    item.IsRead = true;
                }

                if (messages.Any())
                {
                    _context.Messages.UpdateRange(messages);
                    return await _context.SaveChangesAsync() > 0;
                }

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while marking messages as read.");
                throw;
            }
        }
    }
}
