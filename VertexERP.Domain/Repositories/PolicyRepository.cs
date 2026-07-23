using VertexERP.Domain.Repositories;
using VertexERP.Domain.Entities;

namespace VertexERP.Domain.Repositories
{
    public class PolicyRepository : RepositoryBase<PolicyDocuments>, IPolicyRepository
    {
        public PolicyRepository(VertexERPDbContext context) : base(context)
        {

        }
    }
}
