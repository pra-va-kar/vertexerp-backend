using VertexERP.Domain.Response;
using VertexERP.Service.InventoryAssign;

namespace VertexERP.Service.AssetRequest
{
    public interface IAssetRequestService
    {
        Task<PagedList<FilterAssetResponseDto>> FilterAllRequest(BaseFilter filter, string? userId = null, int? Status = null);
        Task<Domain.Entities.AssetRequest> CreateAssetRequest(Domain.Entities.AssetRequest dto);
        Task<Domain.Entities.AssetRequest> EditAssetRequest(EditAssetRequestDto dto, bool isAdminOrManager);
        Task CancelAssetRequest(int assetRequestId, string? remarks);
        Task<PagedList<FilterAssetResponseDto>> FilterMyRequest(BaseFilter filter, int? Status = null);
        Task<AssetRequestPagedList<FilterAssetResponseDto>> FilterMyApprovals(BaseFilter filter, int? Status = null);
        Task RejectAssetRequest(int assetRequestId, string? remarks);
        Task ForwardAssetRequest(int assetRequestId, string newApprover, string? remarks);
        Task ApproveAssetRequest(int assetRequestId, string? remarks);
        Task<PagedList<FilterAssetResponseDto>> UserWiseInventoryAssignmentReport(BaseFilter filter, string userId, int? Status = null);
        Task<Domain.Entities.AssetRequest> InventoryAssign(InventoryAssignDto dto);
        Task ReturnAsset(int assetRequestId, string? remarks);
        Task<AssetResponseDto> GetRequestAssetById(int assetRequestId);
        Task<AssetRequestDetailDto> GetRequestDetailById(int assetRequestId, List<string> errors);
        Task AssignAsset(AssignAssetDto dto, List<string> errors);
    }
}
