using VertexERP.Domain.Entities;

namespace VertexERP.Domain.Repositories
{
    public interface IVendorProposalApproverRepository : IRepositoryBase<VendorProposalApproval>
    {
        Task<List<VendorProposalApproval>> GetAllByPurchaseRequestId(int purchaseRequestId);
        Task<VendorProposalApproval> GetByPurchaseRequestId(int purchaseRequestId);
    }
}
