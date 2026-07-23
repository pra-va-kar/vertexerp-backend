using VertexERP.Domain.Entities;
using VertexERP.Domain.Repositories;

namespace VertexERP.Domain.Repositories
{
    public class AssetRequestLogRepository : RepositoryBase<AssetRequestLog>, IAssetRequestLogRepository
    {
        private readonly VertexERPDbContext _VertexERPDbContext;
        private readonly TimeZoneInfo nepalTimeZone;
        public AssetRequestLogRepository(VertexERPDbContext VertexERPDbContext) : base(VertexERPDbContext)
        {
            nepalTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Nepal Standard Time");
            _VertexERPDbContext = VertexERPDbContext;
        }

    }
}
