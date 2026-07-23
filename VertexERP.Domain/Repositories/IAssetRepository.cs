using VertexERP.Domain.Entities;
using VertexERP.Domain.Response;

namespace VertexERP.Domain.Repositories
{
    public interface IAssetRepository : IRepositoryBase<Asset>
    {
        Task<PagedList<AssetBalanceResponse>> FilterInventoryBalance(BaseFilter filter);
        Task<List<Asset>> GetByIdsAsync(List<int> ids);
    }
}
