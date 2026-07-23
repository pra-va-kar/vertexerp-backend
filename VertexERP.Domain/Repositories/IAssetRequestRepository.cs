using VertexERP.Domain.Entities;
using VertexERP.Domain.Response;

namespace VertexERP.Domain.Repositories
{
    public interface IAssetRequestRepository : IRepositoryBase<AssetRequest>
    {
        Task<PagedList<FilterAssetResponseDto>> FilterMyRequest(BaseFilter filter, string? userId = null, int? status = null);
        Task<AssetRequestPagedList<FilterAssetResponseDto>> FilterMyApprovals(BaseFilter filter, string userId, bool isManager, int? status = null);
    }
}
