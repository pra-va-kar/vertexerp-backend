using VertexERP.Domain.Repositories;
using VertexERP.Domain.Entities;

namespace VertexERP.Domain.Repositories
{
    public class AnnouncementRepository : RepositoryBase<Announcement>, IAnnouncementRepository
    {
        public AnnouncementRepository(VertexERPDbContext context) : base (context)
        {

        }
    }
}
