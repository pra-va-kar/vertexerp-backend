using Microsoft.AspNetCore.Http;

namespace VertexERP.Service.PurchaseOrder
{
    public interface IPurchaseOrderService
    {
        Task<string> SelectedVendorEmail(int purchaseRequestId);
    }
}
