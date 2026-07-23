using System.ComponentModel.DataAnnotations.Schema;

namespace VertexERP.Domain.Entities
{
    public class VendorProposal : EntityBase
    {

        [ForeignKey("PurchaseRequestItem")]
        public int PurchaseRequestItemId { get; set; }
        public virtual PurchaseRequestItem PurchaseRequestItem { get; set; }

        public TaxPayerStatus TaxPayerStatus { get; set; }

        public decimal Price { get; set; }

        public decimal Tax { get; set; }

        public decimal Total { get; set; }
        public DateOnly DateOfSubmission { get; set; }

        [ForeignKey("Vendor")]
        public int VendorId { get; set; }
        public virtual Vender Vendor { get; set; }
    }

    public enum TaxPayerStatus
    {
        PAN = 1,
        VAT = 2,
    }
}
