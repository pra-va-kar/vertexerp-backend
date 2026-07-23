using VertexERP.Domain.Repositories;
using VertexERP.Domain.Entities;

namespace VertexERP.Domain.Repositories
{
    public class ReviewAnswerRepository : RepositoryBase<ReviewAnswers>,IReviewAnswersRepository
    {
        public ReviewAnswerRepository(VertexERPDbContext context) : base(context)
        {
                
        }
    }
}
