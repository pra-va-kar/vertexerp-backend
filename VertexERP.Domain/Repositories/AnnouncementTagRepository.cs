using VertexERP.Domain.Repositories;
using VertexERP.Domain.Entities;

namespace VertexERP.Domain.Repositories
{
    public class AnnouncementTagRepository : RepositoryBase<AnnouncementTag>, IAnnouncementTagRepository
    {
        private readonly VertexERPDbContext _context;

        public AnnouncementTagRepository(VertexERPDbContext context) : base(context)
        {
            _context = context;
        }
    }
}
