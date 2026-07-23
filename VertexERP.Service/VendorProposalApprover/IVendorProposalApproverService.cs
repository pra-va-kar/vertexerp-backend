using VertexERP.Domain.Response;
using VertexERP.Service.PurchaseRequestApproval;

namespace VertexERP.Service.VendorProposalApprover
{
    public interface IVendorProposalApproverService
    {
        Task ApproveVendorRequest(int vendorRequestApprovalId, string? remarks);
        Task RejectVendorRequest(int vendorRequestApprovalId, string? remarks);
        Task<PagedList<VendorProposalApproverDto>> FilterMyRequest(BaseFilter filter);
        Task AddVendorProposalApprovers(int purchaseRequestId, List<string> approvers);
    }
}
