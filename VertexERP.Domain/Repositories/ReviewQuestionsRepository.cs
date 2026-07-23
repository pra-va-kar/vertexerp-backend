using VertexERP.Domain.Entities;

namespace VertexERP.Domain.Repositories
{
    public class ReviewQuestionsRepository : RepositoryBase<ReviewQuestions>, IReviewQuestionsRepository
    {
        public ReviewQuestionsRepository(VertexERPDbContext context) : base(context)
        {
            
        }
    }
}
