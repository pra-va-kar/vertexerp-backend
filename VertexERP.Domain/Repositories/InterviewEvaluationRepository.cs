using VertexERP.Domain.Entities;

namespace VertexERP.Domain.Repositories
{
    public class InterviewEvaluationRepository : RepositoryBase<InterviewEvaluation>, IInterviewEvaluationRepository
    {
        public InterviewEvaluationRepository(VertexERPDbContext context) : base(context)
        {

        }
    }
}
