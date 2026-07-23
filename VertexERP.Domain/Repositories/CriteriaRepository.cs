using Microsoft.EntityFrameworkCore;
using VertexERP.Domain.Entities;

namespace VertexERP.Domain.Repositories
{
    public class CriteriaRepository : RepositoryBase<Criteria>, ICriteriaRepository
    {
        private readonly VertexERPDbContext _context;
        public CriteriaRepository(VertexERPDbContext context) : base(context)
        {
            _context = context;
        }
    }
}
