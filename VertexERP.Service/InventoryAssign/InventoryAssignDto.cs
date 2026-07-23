using System.ComponentModel.DataAnnotations;

namespace VertexERP.Service.InventoryAssign
{
    public class InventoryAssignDto
    {
        [Required(ErrorMessage = "Asset is required.")]
        public int AssetId { get; set; }

        [Required(ErrorMessage = "Requested date is required.")]
        public string RequestedOn { get; set; }

        [Required(ErrorMessage = "User Id is required.")]
        public string UserId { get; set; }

        [Required(ErrorMessage = "Quantity is required.")]
        [Range(1, double.MaxValue, ErrorMessage = "Quantity cannot be zero or less than zero.")]
        public decimal Quantity { get; set; }
        [Required(ErrorMessage = "Remarks is required.")]
        [MaxLength(500, ErrorMessage = "Maximum 500 character remarks is allowed.")]
        public string? Remarks { get; set; }
    }
}
