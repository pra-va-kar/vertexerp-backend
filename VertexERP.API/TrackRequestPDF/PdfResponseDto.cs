using VertexERP.Domain.Enum;
using System.ComponentModel.DataAnnotations;

namespace VertexERP.API.TrackRequestPDF
{
    public class PdfResponseDto
    {
        public int? Id { get; set; }
        public int? AssetId { get; set; }
        public string? AssetName { get; set; }

        public string? RequestedBy { get; set; }

        public decimal? Quantity { get; set; }
        public UnitType? UnitType { get; set; }

        public DateOnly? RequestedOn { get; set; }

        public string? Remarks { get; set; }

        public AssetRequestStatus? StatusName { get; set; }
        public string? ApproverId { get; set; }

        public string? Approver { get; set; }

        public DateTime? ApprovedOn { get; set; }

        public string? ApprovalRemarks { get; set; }
        public string? RequestedByEmail { get; set; }
        public string? RequestedByFullName { get; set; }
    }
}
