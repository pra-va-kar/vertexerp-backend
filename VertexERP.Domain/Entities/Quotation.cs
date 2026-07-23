using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace VertexERP.Domain.Entities
{
    public class Quotation
    {
        public int Id { get; set; }

        [ForeignKey("Vendor")]
        [Required]
        public int VendorId { get; set; }
        public virtual Vender Vendor { get; set; }
        public bool IsApproved { get; set; }

        [ForeignKey("Purchase")]
        [Required]
        public int PurchaseRequestId { get; set; }
        public virtual PurchaseRequest Purchase { get; set; }
        public string? Attachment { get; set; }
        public string? Remarks { get; set; }
    }
}
