using VertexERP.Domain.Entities;

namespace VertexERP.Domain.Repositories
{
    public class ReviewsRepository : RepositoryBase<Reviews>,IReviewsRepository
    {
        public ReviewsRepository(VertexERPDbContext context) : base(context)
        {
            
        }
    }
}
