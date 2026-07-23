using VertexERP.Domain.Entities;
using VertexERP.Domain.Repositories;

namespace VertexERP.Domain.Repositories
{
    public class VenderCategoryRepository : RepositoryBase<VenderCategory>, IVenderCategoryRepository
    {
        private readonly VertexERPDbContext _VertexERPDbContext;
        public VenderCategoryRepository(VertexERPDbContext VertexERPDbContext) : base(VertexERPDbContext)
        {
            _VertexERPDbContext = VertexERPDbContext;
        }
    }
}
