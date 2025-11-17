using Web.Promentum.HttpAggregator.Models;

namespace Web.Promentum.HttpAggregator.Services
{
    public interface IClaimApiClient
    {
        Task<ApiResponse<PagedResponse<ClaimRequestResponse>>> GetPendingCompanyClaimsAsync(int? pageNumber, int? pageSize);
    }
}
