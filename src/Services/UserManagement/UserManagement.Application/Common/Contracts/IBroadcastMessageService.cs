using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Application.Common.Models.BroadcastMessage;

namespace UserManagement.Application.Common.Contracts
{
    public interface IBroadcastMessageService
    {
        Task<ApiResponse<Guid>> CreateAsync(BroadcastMessageDto dto);
        Task<IEnumerable<BroadcastMessageDto>> GetByCompanyIdAsync(Guid companyId);
        Task<ApiResponse<bool>> DeleteAsync(Guid id);
    }
}
