using VertexERP.Domain.Entities;

namespace VertexERP.Domain.Repositories
{
    public interface IPurchaseRequestApprovalRepository : IRepositoryBase<PurchaseRequestApproval>
    {
        Task<List<PurchaseRequestApproval>> GetAllByPurchaseRequestId(int purchaseRequestId);
    }
}
