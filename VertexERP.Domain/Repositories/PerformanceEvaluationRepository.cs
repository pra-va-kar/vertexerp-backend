using VertexERP.Domain.Repositories;
using VertexERP.Domain.Entities;

namespace VertexERP.Domain.Repositories
{
    public class PerformanceEvaluationRepository : RepositoryBase<PerformanceEvaluation>, IPerformanceEvaluationRepository
    {
        public PerformanceEvaluationRepository(VertexERPDbContext context) : base(context)
        {
                
        }
    }
}