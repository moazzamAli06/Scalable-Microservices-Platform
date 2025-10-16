using Web.Promentum.HttpAggregator.Models;

namespace Web.Promentum.HttpAggregator.Services
{
    public interface IClaimApiClient
    {
        Task<ApiResponse<PagedResponse<ClaimData>>> GetPendingCompanyClaimsAsync(int? pageNumber, int? pageSize);
    }
}
