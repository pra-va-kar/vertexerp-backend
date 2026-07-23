using VertexERP.Domain.Enum;
using VertexERP.Domain.Repositories;
using VertexERP.Domain.Response;

namespace VertexERP.Service.AssetBalance
{
    public class AssetBalanceService : IAssetBalanceService
    {
        private readonly IAssetRequestRepository _assetRequestRepository;
        private readonly IAssetRepository _assetRepository;
        private readonly IHttpContextProvider _httpContextProvider;
        TimeZoneInfo nepalTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Nepal Standard Time");
        public AssetBalanceService(IAssetRequestRepository assetRequestRepository,
            IHttpContextProvider httpContextProvider,
            IAssetRepository assetRepository)
        {
            _assetRequestRepository = assetRequestRepository;
            _httpContextProvider = httpContextProvider;
            _assetRepository = assetRepository;
        }

        public async Task<AssetBalanceResponseDto> GetBalance(int assetId)
        {
            var asset = await _assetRepository.GetById(assetId);
            var assignedAssets = (await _assetRequestRepository.FindByCondition(x => x.AssetId == assetId && x.IsDeleted == false && x.Status == AssetRequestStatus.Approved))?.Sum(x => x.Quantity) ?? 0;
            decimal balance = (asset?.Quantity??0)-assignedAssets;
            var response = new AssetBalanceResponseDto
            {
                Id = asset.Id,
                Name = asset.Name,
                Quantity = asset.Quantity,
                Balance = balance,
                Description = asset.Description,
                UnitPrice = asset.UnitPrice,
                PurchaseDate = asset.PurchaseDate,
                Supplier = asset.Supplier
            };
            return response;
        }

        public async Task<PagedList<AssetBalanceResponseDto>> Filter(BaseFilter filter)
        {
            var pagedAssets = await _assetRepository.FilterInventoryBalance(filter);
            var assets = await _assetRepository.GetByIdsAsync(pagedAssets.Items.Select(x => x.Id).ToList());
            var assetBalanceResponseDtos = new List<AssetBalanceResponseDto>();
            foreach (var item in pagedAssets.Items)
            {
                assetBalanceResponseDtos.Add(new AssetBalanceResponseDto
                {
                    Id = item.Id,
                    Name = item.Name,
                    Quantity = item.Quantity,
                    Balance = item.Balance,
                    Description = assets.FirstOrDefault(x => x.Id == item.Id)?.Description,
                    UnitPrice = assets.FirstOrDefault(x => x.Id == item.Id)?.UnitPrice,
                    PurchaseDate = assets.FirstOrDefault(x => x.Id == item.Id)?.PurchaseDate,
                    Supplier = assets.FirstOrDefault(x => x.Id == item.Id)?.Supplier
                });
            }
            return new PagedList<AssetBalanceResponseDto>(assetBalanceResponseDtos, pagedAssets.TotalCount, pagedAssets.CurrentPage, pagedAssets.PageSize);
        }
    }
}
