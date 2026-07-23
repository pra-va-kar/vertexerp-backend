using VertexERP.Domain.Entities;
using VertexERP.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace VertexERP.Domain.Repositories
{
    public class PurchaseRequestApprovalRepository : RepositoryBase<PurchaseRequestApproval>, IPurchaseRequestApprovalRepository
    {
        private readonly VertexERPDbContext _VertexERPDbContext;
        private readonly TimeZoneInfo nepalTimeZone;
        public PurchaseRequestApprovalRepository(VertexERPDbContext VertexERPDbContext) : base(VertexERPDbContext)
        {
            nepalTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Nepal Standard Time");
            _VertexERPDbContext = VertexERPDbContext;
        }

        public async Task<List<PurchaseRequestApproval>> GetAllByPurchaseRequestId(int purchaseRequestId)
        {
            return await _VertexERPDbContext.PurchaseRequestApprovals
                                        .Where(q => q.PurchaseRequestId == purchaseRequestId)
                                        .ToListAsync();
        }
    }
}
