using VertexERP.Common.Response;
using VertexERP.Service.PurchaseOrder;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace VertexERP.API.PurchaseOrder
{
    [ApiExplorerSettings(GroupName = "Procurement")]
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "SuperAdmin, Admin")]
    public class PurchaseOrderController : ControllerBase
    {
        private readonly IPurchaseOrderService _purchaseOrderService;
        public PurchaseOrderController(IPurchaseOrderService purchaseOrderService)
        {
           _purchaseOrderService = purchaseOrderService;
        }
        [HttpPost("vendorSelection-Email")]
        public async Task<IActionResult> SelectedVendorEmail(int purchaseRequestId)
        {
            try
            {
                var data = await _purchaseOrderService.SelectedVendorEmail(purchaseRequestId);
                return Ok(new ApiResponse(data));
            }
            catch (Exception ex)
            {
                var errors = new List<string> { ex.Message };
                return StatusCode(StatusCodes.Status400BadRequest, new ApiResponse { StatusCode = HttpStatusCode.BadRequest, Errors = errors });
            }
        }
    }
}
