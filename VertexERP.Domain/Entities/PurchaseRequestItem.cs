using System.ComponentModel.DataAnnotations.Schema;

namespace VertexERP.Domain.Entities
{
    public class PurchaseRequestItem 
    {
        public int Id { get; set; }
        [ForeignKey("PurchaseRequest")]
        public int PurchaseRequestId { get; set; }
        public required string Description { get; set; }
        public required string UnitType { get; set; }
        public int Quantity { get; set; }
        public decimal EstimatedUnitCost { get; set; }
        public string? Remarks { get; set; }
        public DateTime? CreatedOn { get; set; } = DateTime.Now;
        public virtual PurchaseRequest PurchaseRequest { get; set; }    
    }
}