using Network.Application.Common.Dtos;
using Network.Application.Common.Dtos.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Network.Application.Common.Contracts
{
    public interface IInvitationRequestService
    {
        Task<ApiResponse<List<InvitationRequestDto>>> GetAllInvitationRequestsByUserIdAsync(Guid userId);
        Task<InvitationRequestDto> GetInvitationRequestByIdAsync(Guid id);
        Task<ApiResponse<InvitationRequestDto>> CreateInvitationRequestAsync(InvitationRequestDto invitationRequestDto);
        Task<ApiResponse<bool>> UpdateInvitationRequestAsync(Guid userId, InvitationRequestDto invitationRequestDto);
        Task<ApiResponse<bool>> DeleteInvitationRequestAsync(Guid userId, Guid senderId);
    }
}
