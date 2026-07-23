using VertexERP.Common.Response;
using VertexERP.Domain.Enum;

namespace VertexERP.Service.ReferenceMaterial
{
    public interface IReferenceMaterialService
    {
        Task SaveReferenceMaterialTracking(ReferenceMaterialCompletionStatus status, Guid userId);
        Task SaveReferenceMaterial(List<ReferenceMaterialDto> materials, string userId);
        Task<ReferenceMaterialResponseDto?> GetReferenceMaterial(string userId);
        Task<ReferenceMaterialDetailedResponseDto> GetAllReferenceMaterialDetailedResponse(string filterQuery = null, int pageSize = 10, int pageCount = 1);
        Task<ReferenceMaterialTrackingDetailedResponseDto> GetReferenceMaterialTracking(string filterQuery = null, int pageSize = 10, int pageCount = 1);

    }
}
