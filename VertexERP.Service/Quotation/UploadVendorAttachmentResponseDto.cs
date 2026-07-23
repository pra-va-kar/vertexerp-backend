using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VertexERP.Service.Quotation
{
    public class UploadVendorAttachmentResponseDto
    {
        public int QuotationId { get; set; }
        public string VendorAttachment { get; set; }
    }
}
