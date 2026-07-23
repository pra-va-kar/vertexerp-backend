namespace VertexERP.Service.PhysicalVerfication
{
    public class PhysicalVerificationResponse
    {
        public int Id { get; set; }

        public int AssetRequestId { get; set; }

        public DateOnly VerifiedOn { get; set; }

        public string Remarks { get; set; }
        public string AssetName { get; set; }

        public string Status { get; set; }
        public decimal Quantity { get; set; }
    }
}
