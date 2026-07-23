using VertexERP.Common.Response;
using VertexERP.Domain.Entities;

namespace VertexERP.Domain.Repositories
{
    public interface IReferenceMaterialRepository : IRepositoryBase<ReferenceMaterial>
    {
        Task<ReferenceMaterialDetailedResponseDto> GetReferenceMaterials(string filterQuery = null, int pageSize = 10, int pageCount = 1);
        Task<ReferenceMaterialTrackingDetailedResponseDto> GetReferenceMaterialTracking(string filterQuery = null, int pageSize = 10, int pageCount = 1);
    }
}
