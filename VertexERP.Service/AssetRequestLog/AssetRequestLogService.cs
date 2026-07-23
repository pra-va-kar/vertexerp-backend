using VertexERP.Domain.Repositories;

namespace VertexERP.Service.AssetRequestLog
{
    public class AssetRequestLogService : IAssetRequestLogService
    {
        private readonly IAssetRequestLogRepository _assetRequestLogRepository;
        public AssetRequestLogService(IAssetRequestLogRepository assetRequestLogRepository)
        {
            _assetRequestLogRepository = assetRequestLogRepository;
        }
    }
}
