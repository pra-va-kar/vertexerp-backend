using System.ComponentModel.DataAnnotations;

namespace VertexERP.Service.PhysicalVerfication
{
    public class PhysicalVerificationRequestDto
    {
        [Required(ErrorMessage = "Asset Id is required.")]
        public int AssetRequestId { get; set; }

        [Required(ErrorMessage = "Verified date is required.")]
        public string VerifiedOn { get; set; }

        [Required(ErrorMessage = "Physical Verification Remarks is required.")]
        public string Remarks { get; set; }

        [Range(1, 3, ErrorMessage = "Status must be between 1 and 3.")]
        public int Status { get; set; }
    }
}
