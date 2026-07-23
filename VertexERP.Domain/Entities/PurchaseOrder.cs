using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VertexERP.Domain.Entities
{
    public class PurchaseOrder
    {
        public int Id { get; set; }

        [ForeignKey("Vendor")]
        [Required] 
        public int VendorId { get; set; }
        public virtual Vender Vendor { get; set; }
        public string? Attachment { get; set; }
        public string? Remarks { get; set; }
        [ForeignKey("Purchase")]
        [Required]
        public int PurchaseRequestId { get; set; }
        public virtual PurchaseRequest Purchase { get; set; }
    }
}
