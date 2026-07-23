
using VertexERP.Domain.Enum;
using System.ComponentModel.DataAnnotations.Schema;

namespace VertexERP.Domain.Entities
{
    public class VendorProposalApproval
    {
        public int Id { get; set; }
        public string Approver { get; set; }
        public string? Remarks { get; set; }
        public DateTimeOffset? Date { get; set; } = DateTimeOffset.Now;
        public VendorProposalApproverStatus Status { get; set; } = VendorProposalApproverStatus.BIDSendForApproval;
        [ForeignKey("PurchaseRequest")]
        public int PurchaseRequestId { get; set; }
        public virtual PurchaseRequest PurchaseRequest { get; set; }
    }
}
