using VertexERP.Domain.Entities;
using VertexERP.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace VertexERP.Domain.Repositories
{
    public class PurchaseOrderRepository : RepositoryBase<PurchaseOrder>, IPurchaseOrderRepository
    {
        private readonly VertexERPDbContext _VertexERPDbContext;
        private readonly TimeZoneInfo nepalTimeZone;
        public PurchaseOrderRepository(VertexERPDbContext VertexERPDbContext) : base(VertexERPDbContext)
        {
            nepalTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Nepal Standard Time");
            _VertexERPDbContext = VertexERPDbContext;
        }
        public async Task<PurchaseOrder> GetByPurchaseRequestId(int purchaseRequestId)
        {
            return await _VertexERPDbContext.PurchaseOrders.FirstOrDefaultAsync(x => x.PurchaseRequestId == purchaseRequestId);
        }

    }
}
