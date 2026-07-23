using VertexERP.Domain.Entities;

namespace VertexERP.Domain.Repositories
{
    public class OfficeEventRepository : RepositoryBase<OfficeEvent>, IOfficeEventRepository
    {
        public OfficeEventRepository(VertexERPDbContext repositoryContext): base(repositoryContext)
        {

        }
    }
}
