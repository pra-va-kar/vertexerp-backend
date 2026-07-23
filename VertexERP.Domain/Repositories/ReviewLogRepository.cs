using VertexERP.Domain.Entities;

namespace VertexERP.Domain.Repositories
{
    public class ReviewLogRepository : RepositoryBase<ReviewLog>, IReviewLogRepository
    {
        public ReviewLogRepository(VertexERPDbContext context) : base(context)
        {

        }
    }
}
