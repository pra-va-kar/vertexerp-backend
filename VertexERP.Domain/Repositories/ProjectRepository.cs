using VertexERP.Domain.Entities;

namespace VertexERP.Domain.Repositories
{
    public class ProjectRepository : RepositoryBase<Project>
    {
        public ProjectRepository(VertexERPDbContext context) : base(context)
        {
               
        }
    }
}
