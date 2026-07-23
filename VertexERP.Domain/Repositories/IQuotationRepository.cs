using VertexERP.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace VertexERP.Domain.Repositories
{
    public interface IQuotationRepository : IRepositoryBase<Quotation>
    {
        Task<Quotation> FindByPurchaseRequestItemIdAndVendorId(int purchaseRequestId, int vendorId);
        Task<IEnumerable<Quotation>> GetByPurchaseRequestId(int purchaseRequestId);
    }
}
