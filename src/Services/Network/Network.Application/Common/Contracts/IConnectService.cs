using Network.Application.Common.Dtos;
using Network.Application.Common.Dtos.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Network.Application.Common.Contracts
{
    public interface IConnectService
    {
        Task<ApiResponse<ConnectDto>> GetAllConnectionsByUserIdAsync(Guid userId);
        Task<ApiResponse<ConnectDto>> GetConnectionByIdAsync(Guid id);
        Task<ApiResponse<bool>> CreateConnectionAsync(ConnectDto connectDto);
        Task<ApiResponse<bool>> UpdateConnectionAsync(ConnectDto connectDto);
        Task<ApiResponse<bool>> DeleteConnectionAsync(Guid id);
    }
}
