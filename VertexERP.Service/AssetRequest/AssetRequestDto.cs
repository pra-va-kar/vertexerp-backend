using System.ComponentModel.DataAnnotations;
using System.Runtime.InteropServices.Marshalling;
using VertexERP.Domain.Enum;

namespace VertexERP.Service.AssetRequest
{
    public class AssetRequestDto
    {
        [Required(ErrorMessage = "Asset is required.")]
        public int AssetId { get; set; }

        [Required(ErrorMessage = "Quantity is required.")]
        [Range(1, double.MaxValue, ErrorMessage = "Quantity cannot be zero or less than zero.")]
        public decimal Quantity { get; set; }
        public string? Remarks { get; set; }
        public string? RedirectingUrl { get; set; }

    }

    public class AssetResponseDto : AssetRequestDto
    {
        public int Id { get; set;}
        public string RequestedBy {  get; set; }

    }
    public class AssetRequestDetailDto
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string AssetName { get; set; }
        public AssetType AssetType { get; set; }
        public string AssetTypeName { get; set; }
        public string UnitTypeName { get; set; }
        public string? ApproverRemarks { get; set; }
        public decimal Quantity { get; set; }
        public string Designation { get; set; }
        public string Department { get; set; }
        public DateOnly RequestedDate { get; set; }
        public string? Remarks { get; set; }
        public AssetRequestStatus Status { get; set; }
        public string StatusName { get; set; }
    }
}
