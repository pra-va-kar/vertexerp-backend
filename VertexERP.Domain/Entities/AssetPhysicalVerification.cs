using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VertexERP.Domain.Entities
{
    public class AssetPhysicalVerification : EntityBase
    {
        [ForeignKey("AssetRequest")]
        [Required]
        public int AssetRequestId { get; set; }
        public virtual AssetRequest AssetRequest { get; set; }

        [Required]
        public DateOnly VerifiedOn { get; set; }
        
        [Required]
        public string Remarks { get; set; }

        public PhysicalVerificationStatus Status { get; set; } = PhysicalVerificationStatus.Good;
    }

    public enum PhysicalVerificationStatus
    {
        [DisplayString("Good")]
        Good = 1,
        [DisplayString("Needs Repair")]
        NeedsRepair = 2,
        [DisplayString("Bad")]
        Bad = 3,
    }
}