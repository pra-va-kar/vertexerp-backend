using VertexERP.Domain.Response;

namespace VertexERP.Service.AssetBalance
{
    public interface IAssetBalanceService
    {
        Task<AssetBalanceResponseDto> GetBalance(int assetId);
        Task<PagedList<AssetBalanceResponseDto>> Filter(BaseFilter filter);
    }
}
