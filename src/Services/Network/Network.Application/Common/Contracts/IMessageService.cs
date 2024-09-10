using Network.Application.Common.Dtos;
using Network.Application.Common.Dtos.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Network.Application.Common.Contracts
{
    public interface IMessageService
    {
        Task<PagedResponse<MessageDto>> GetAllMessagesAsync(Guid userId, Guid senderId, int pageNumber, int pageSize);
        Task<IEnumerable<MessageDto>> GetAllMessagesAsync();
        Task<ApiResponse<MessageDto>> GetMessageByIdAsync(Guid id);
        Task<ApiResponse<bool>> SendMessageAsync(MessageDto messageDto);
        Task<ApiResponse<bool>> UpdateMessageAsync(MessageDto messageDto);
        Task<ApiResponse<bool>> DeleteMessageAsync(Guid id);
        Task<ApiResponse<bool>> MarkMessageAsReadAsync(Guid id);
    }
}
