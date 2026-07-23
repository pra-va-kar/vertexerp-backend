using VertexERP.Domain.Repositories;
using VertexERP.Domain.Entities;

namespace VertexERP.Domain.Repositories
{
    public class CompetencyRepository : RepositoryBase<Competency>, ICompetencyRepository
    {
        public CompetencyRepository(VertexERPDbContext context) : base(context)
        {
                
        }
    }
}
