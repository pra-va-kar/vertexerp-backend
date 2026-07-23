using VertexERP.Domain.Enum;
using VertexERP.Domain.Response;

namespace VertexERP.Service.AssetCategory
{
    public interface IAssetCategoryService
    {
        Task<string> AddEditAssetCategory(AssetCategoryDTO dto);
        Task<string> DeleteAssetCategory(int assetCategoryId);
        Task<PagedList<AssetCategoryResponseDTO>> FilterAssetCategory(BaseFilter filter);
        Task<bool> IsNameUnique(string Name, AssetType type, int? Id = null);
        Task<List<AssetCategoryDropDownDTO>> GetAssetCategoriesList(AssetType assetType);
        Task<List<TypeWiseAssetCategoryDTO>> GetAssetsUnderCategories();
    }
}