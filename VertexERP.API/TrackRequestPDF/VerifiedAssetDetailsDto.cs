namespace VertexERP.API.TrackRequestPDF
{
    public class VerifiedAssetDetailsDto
    {
        public int AssetRequestId {  get; set; }
        public string Status { get; set; }
        public DateOnly VerifiedOn { get; set; }
        public string? Remarks { get; set; }

    }
    
}
