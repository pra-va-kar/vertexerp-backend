using System.ComponentModel.DataAnnotations;

namespace VertexERP.Service.AssetRequest
{
    public class EditAssetRequestDto
    {
        [Required]
        public int Id { get; set; }

        [Required(ErrorMessage = "Asset is required.")]
        public int AssetId { get; set; }

        [Required(ErrorMessage = "Quantity is required.")]
        [Range(1, double.MaxValue, ErrorMessage = "Quantity cannot be zero or less than zero.")]
        public decimal Quantity { get; set; }

        [MaxLength(500, ErrorMessage = "Maximum 500 character remarks is allowed.")]
        public string? Remarks { get; set; }

        [Required(ErrorMessage = "Approver is required.")]
        public string Approver { get; set; }
        public string? RedirectionUrl { get; set; }
    }
}
