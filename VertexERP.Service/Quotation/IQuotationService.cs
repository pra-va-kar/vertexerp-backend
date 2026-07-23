using VertexERP.Domain.Response;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VertexERP.Service.Quotation
{
    public interface IQuotationService
    {
        Task<PagedList<Domain.Entities.Quotation>> GetQuotationByPurchaseRequestId([Required] int purchaseRequestId, BaseFilter filter);
        Task<UploadVendorAttachmentResponseDto> UploadVendorAttachment(int quotationId, IFormFile vendorAttachment, string remarks);
    }
}
