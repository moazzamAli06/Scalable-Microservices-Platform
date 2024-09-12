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
    public class InvitationRequestService : IInvitationRequestService
    {
        private readonly NetworkDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<InvitationRequestService> _logger;

        public InvitationRequestService(NetworkDbContext context, IMapper mapper, ILogger<InvitationRequestService> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ApiResponse<InvitationRequestDto>> GetAllInvitationRequestsByUserIdAsync(Guid userId)
        {
            _logger.LogInformation($"Fetching all invitation requests for userId {userId}");
            try
            {
                var invitations = await _context.InvitationRequests.Where(x => x.ReceiverId == userId).ToListAsync();
                if (invitations == null) throw new ApiException("Message not found", 404);

                var invitationDtos = _mapper.Map<InvitationRequestDto>(invitations);
                return new ApiResponse<InvitationRequestDto>(true, "invitations retrieved successfully", invitationDtos);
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
                var newInvitation = _mapper.Map<InvitationRequest>(invitationRequestDto);
                if (newInvitation == null) throw new ApiException("Invitation not found", 404);

                _context.InvitationRequests.Add(newInvitation);
                await _context.SaveChangesAsync();
                var response = _mapper.Map<InvitationRequestDto>(newInvitation);

                return new ApiResponse<InvitationRequestDto>(true, "Invitation updated successfully", response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while creating a new invitation request.");
                throw new ApiException("Error sending invitation requests", 500);
            }
        }

        public async Task<ApiResponse<bool>> UpdateInvitationRequestAsync(InvitationRequestDto invitationRequestDto)
        {
            _logger.LogInformation($"Updating invitation request with ID: {invitationRequestDto.Id}");
            try
            {
                var existingInvitation = await _context.InvitationRequests.FindAsync(invitationRequestDto.Id);
                if (existingInvitation == null) throw new ApiException("Invitation not found", 404);

                _mapper.Map(invitationRequestDto, existingInvitation);

                _context.InvitationRequests.Update(existingInvitation);
                var response = await _context.SaveChangesAsync() > 0 ? true : false;

                return new ApiResponse<bool>(true, "Invitation updated successfully", response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"An error occurred while updating the invitation request with ID: {invitationRequestDto.Id}");
                throw;
            }
        }

        public async Task<ApiResponse<bool>> DeleteInvitationRequestAsync(Guid id)
        {
            _logger.LogInformation($"Deleting invitation request with ID: {id}");
            try
            {
                var invitation = await _context.InvitationRequests.FindAsync(id);
                if (invitation == null) throw new ApiException("Inviation not found", 404);

                _context.InvitationRequests.Remove(invitation);
                var response = await _context.SaveChangesAsync() > 0 ? true : false;

                return new ApiResponse<bool>(true, "Invitation deleted successfully", response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"An error occurred while deleting the invitation request with ID: {id}");
                throw;
            }
        }
    }
}
