using VertexERP.Domain.Enum;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VertexERP.Domain.Entities
{
    public class AssetRequest : EntityBase
    {
        [ForeignKey("Asset")]
        [Required]
        public int AssetId { get; set; }
        public virtual Asset Asset { get; set; }

        [Required]
        public string RequestedBy { get; set; }

        [Required]
        public decimal Quantity { get; set; }

        [Required]
        public DateOnly RequestedOn { get; set; }

        public string? Remarks { get; set; }

        public AssetRequestStatus Status { get; set; } = AssetRequestStatus.Pending;

        public string? Approver { get; set; }
        
        public DateOnly? ApprovedOn { get; set; }

        public string? ApprovalRemarks { get; set; }

        public bool IsDeleted { get; set; } = false;
        public decimal? RequestedQuantity { get; set; }
    }
}
