using VertexERP.Domain.Response;

namespace VertexERP.Service.Asset
{
    public interface IAssetService
    {
        Task<string> AddEditAsset(AssetRequestCreateDto dto);
        Task<bool> IsNameUnique(string Name, int? Id = null);
        Task<bool> IsCodeUnique(string Code, int? Id = null);
        Task DeleteAsset(int id);
        Task<PagedList<Domain.Entities.Asset>> FilterAssets(BaseFilter filter);
        Task<Domain.Entities.Asset> Find(int id);
        Task<int> GetAllAssetCount();
        Task<string> AssignAssets(AssetAssignDTO dto, string loggedInUserId);
    }
}
