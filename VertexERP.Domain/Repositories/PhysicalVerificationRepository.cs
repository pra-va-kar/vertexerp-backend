using VertexERP.Domain.Entities;
using VertexERP.Domain.Repositories;

namespace VertexERP.Domain.Repositories
{
    public class PhysicalVerificationRepository : RepositoryBase<AssetPhysicalVerification>, IPhysicalVerificationRepository
    {
        private readonly VertexERPDbContext _VertexERPDbContext;
        public PhysicalVerificationRepository(VertexERPDbContext VertexERPDbContext) : base(VertexERPDbContext)
        {
            _VertexERPDbContext = VertexERPDbContext;
        }
    }
}
