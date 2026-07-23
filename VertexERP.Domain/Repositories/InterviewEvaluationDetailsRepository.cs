using VertexERP.Domain.Entities;

namespace VertexERP.Domain.Repositories
{
    public class InterviewEvaluationDetailsRepository : RepositoryBase<InterviewEvaluationDetails>, IInterviewEvaluationDetailsRepository
    {
        public InterviewEvaluationDetailsRepository(VertexERPDbContext context) : base(context)
        {

        }
    }
}
