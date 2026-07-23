using VertexERP.Domain.Enum;

namespace VertexERP.Domain.Response
{
    public class FilterAssetResponseDto
    {
        public int Id { get; set; }
        public int AssetId { get; set; }
        public string? AssetName { get; set; }
        public DateOnly? RequestedOn { get; set; }
        public decimal Quantity { get; set; }
        public decimal? RequestedQuantity { get; set; }
        public string? Department { get; set; }
        public string? Designation { get; set; }
        public string? Remarks { get; set; }
        public string ApproverId { get; set; }
        public string Approver { get; set; }
        public DateTime? ApprovedOn { get; set; }
        public string? ApprovalRemarks { get; set; }
        public int StatusId { get; set; }
        public string? StatusName { get; set; }
        public string? RequestedByEmail { get; set; }
        public string? RequestedByFullName { get; set; }
        public string? AssetType { get; set; }
        public string? UnitType { get; set; }
        public string Description { get; set; }

    }
    public class InventoryAssignmentReportResponseDto
    {
        public int Id { get; set; }
        public int AssetId { get; set; }
        public string? AssetName { get; set; }
        public DateOnly? RequestedOn { get; set; }
        public decimal AssignedQuantity { get; set; }
        public decimal? RequestedQuantity { get; set; }
        public string? Remarks { get; set; }
        public string ApproverId { get; set; }
        public string Approver { get; set; }
        public DateTime? ApprovedOn { get; set; }
        public string? ApprovalRemarks { get; set; }
        public int StatusId { get; set; }
        public string? StatusName { get; set; }
        public string? RequestedByEmail { get; set; }
        public string? RequestedByFullName { get; set; }
        public string? AssetType { get; set; }
        public string? UnitType { get; set; }

    }
}
