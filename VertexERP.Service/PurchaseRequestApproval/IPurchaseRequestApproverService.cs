using VertexERP.Domain.Response;

namespace VertexERP.Service.PurchaseRequestApproval
{
    public interface IPurchaseRequestApproverService
    {
        Task ApprovePurchaseRequest(int purchaseRequestApprovalId, string? remarks);
        Task RejectPurchaseRequest(int purchaseRequestApprovalId, string? remarks);
        Task ForwardPurchaseRequest(int purchaseRequestApprovalId, string? remarks, string newApprover);
        Task<PagedList<PurchaseRequestApproverDto>> FilterMyRequest(BaseFilter filter);
        
    }
}
