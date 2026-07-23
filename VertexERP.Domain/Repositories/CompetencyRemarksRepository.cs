using VertexERP.Domain.Repositories;
using VertexERP.Domain.Entities;

namespace VertexERP.Domain.Repositories
{
    public class CompetencyRemarksRepository : RepositoryBase<CompetencyRemarks>, ICompetencyRemarksRepository
    {
        public CompetencyRemarksRepository(VertexERPDbContext context):base(context)
        {
                
        }
    }
}
