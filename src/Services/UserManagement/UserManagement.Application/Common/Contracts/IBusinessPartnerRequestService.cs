using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Application.Common.Dtos.Response;
using UserManagement.Application.Common.Dtos;

namespace UserManagement.Application.Common.Contracts
{
    public interface IBusinessPartnerRequestService
    {
        Task<ApiResponse<PagedResponse<BusinessPartnerRequestDto>>> GetBusinessPartnerRequestsAsync(int pageNumber, int pageSize);
        Task<ApiResponse<BusinessPartnerRequestDto>> GetBusinessPartnerRequestByIdAsync(Guid id);
        Task<ApiResponse<BusinessPartnerRequestDto>> CreateBusinessPartnerRequestAsync(BusinessPartnerRequestDto businessPartnerRequestDto);
        Task<ApiResponse<BusinessPartnerRequestDto>> UpdateBusinessPartnerRequestAsync(BusinessPartnerRequestDto businessPartnerRequestDto);
        Task<ApiResponse<bool>> DeleteBusinessPartnerRequestAsync(Guid id);
    }
}
