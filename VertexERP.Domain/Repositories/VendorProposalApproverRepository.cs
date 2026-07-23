
using VertexERP.Domain.Entities;
using VertexERP.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace VertexERP.Domain.Repositories
{
    public class VendorProposalApproverRepository : RepositoryBase<VendorProposalApproval>, IVendorProposalApproverRepository
    {
        private readonly VertexERPDbContext _VertexERPDbContext;
        private readonly TimeZoneInfo nepalTimeZone;
        public VendorProposalApproverRepository(VertexERPDbContext VertexERPDbContext) : base(VertexERPDbContext)
        {
            nepalTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Nepal Standard Time");
            _VertexERPDbContext = VertexERPDbContext;
        }

        public async Task<List<VendorProposalApproval>> GetAllByPurchaseRequestId(int purchaseRequestId)
        {
            return await _VertexERPDbContext.VendorProposalApprovals
                                        .Where(q => q.PurchaseRequestId == purchaseRequestId)
                                        .ToListAsync();
        }
        public async Task<VendorProposalApproval> GetByPurchaseRequestId(int purchaseRequestId)
        {
            return await _VertexERPDbContext.VendorProposalApprovals.FirstOrDefaultAsync(x => x.PurchaseRequestId == purchaseRequestId);
        }
    }
}
