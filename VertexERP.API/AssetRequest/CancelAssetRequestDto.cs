namespace VertexERP.API.AssetRequest
{
    public class RedirectingUrlDTO
    {
        public string? RedirectingUrl { get; set; }
    }
    public class CancelAssetRequestDto : RedirectingUrlDTO
    {
        public int AssetRequestId { get; set; }
        public string? Remarks { get; set; }
    }

    public class RejectAssetRequestDto : RedirectingUrlDTO
    {
        public int AssetRequestId { get; set; }
        public string? RejectRemarks { get; set; }
    }

    public class ForwardRequestDto : RedirectingUrlDTO
    {
        public int AssetRequestId { get; set; }
        public string? ForwardRemarks { get; set; }
    }

    public class ApproveAssetRequestDto : RedirectingUrlDTO
    {
        public int AssetRequestId { get; set; }
        public string? ApproveRemarks { get; set; }
    }

    public class ReturnAssetRequestDto : RedirectingUrlDTO
    {
        public int AssetRequestId { get; set; }
        public string? ReturnRemarks { get; set; }
    }
}
