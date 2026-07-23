using VertexERP.Domain.Entities;
using VertexERP.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace VertexERP.Domain.Repositories
{
    public class QuotationRepository : RepositoryBase<Quotation>, IQuotationRepository
    {
        private readonly VertexERPDbContext _VertexERPDbContext;
        private readonly TimeZoneInfo nepalTimeZone;
        public QuotationRepository(VertexERPDbContext VertexERPDbContext) : base(VertexERPDbContext)
        {
            nepalTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Nepal Standard Time");
            _VertexERPDbContext = VertexERPDbContext;
        }
        public async Task<Quotation> FindByPurchaseRequestItemIdAndVendorId(int purchaseRequestId, int vendorId)
        {
            return await _VertexERPDbContext.Quotations
                .FirstOrDefaultAsync(q => q.PurchaseRequestId == purchaseRequestId && q.VendorId == vendorId);
        }
        public async Task<IEnumerable<Quotation>> GetByPurchaseRequestId(int purchaseRequestId)
        {
            return await _VertexERPDbContext.Quotations.Where(q => q.PurchaseRequestId == purchaseRequestId).ToListAsync();
        }

    }
}
