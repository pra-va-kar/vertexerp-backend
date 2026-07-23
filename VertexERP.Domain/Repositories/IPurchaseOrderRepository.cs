using VertexERP.Domain.Entities;

namespace VertexERP.Domain.Repositories
{
    public interface IPurchaseOrderRepository : IRepositoryBase<PurchaseOrder>
    {
        Task<PurchaseOrder> GetByPurchaseRequestId(int purchaseRequestId);
    }
}
