using VertexERP.Domain.Entities;
using VertexERP.Domain.Repositories;

namespace VertexERP.Domain.Repositories
{
    public class PurchaseRequestRepository : RepositoryBase<PurchaseRequest>, IPurchaseRequestRepository
    {
        private readonly VertexERPDbContext _VertexERPDbContext;
        private readonly TimeZoneInfo nepalTimeZone;
        public PurchaseRequestRepository(VertexERPDbContext VertexERPDbContext) : base(VertexERPDbContext)
        {
            nepalTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Nepal Standard Time");
            _VertexERPDbContext = VertexERPDbContext;
        }
    }
}
