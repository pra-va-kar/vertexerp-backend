using VertexERP.Domain.Enum;
using System.ComponentModel.DataAnnotations.Schema;

namespace VertexERP.Domain.Entities
{
    public class PurchaseRequestApproval
    {
        public int Id { get; set; }
        public string Approver { get; set; }
        public string? Remarks { get; set; }
        public PurchaseRequestApproverStatus Status { get; set; } = PurchaseRequestApproverStatus.SendForApproval;
        [ForeignKey("PurchaseRequest")]
        public int PurchaseRequestId { get; set; }
        public virtual PurchaseRequest PurchaseRequest { get; set; }
        public DateTime? CreatedOn { get; set; } = DateTime.UtcNow;
    }
}
