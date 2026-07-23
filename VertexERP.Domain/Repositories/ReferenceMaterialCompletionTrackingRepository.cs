using VertexERP.Domain.Entities;

namespace VertexERP.Domain.Repositories
{
    public class ReferenceMaterialCompletionTrackingRepository : RepositoryBase<ReferenceMaterialCompletionTracking>,IReferenceMaterialCompletionTrackingRepository
    {
        public ReferenceMaterialCompletionTrackingRepository(VertexERPDbContext context) : base(context)
        {
            
        }
    }
}
