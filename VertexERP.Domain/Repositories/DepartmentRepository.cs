using VertexERP.Domain.Repositories;
using VertexERP.Domain.Entities;

namespace VertexERP.Domain.Repositories
{
    public class DepartmentRepository: RepositoryBase<Department>, IDepartmentRepository
    {
        public DepartmentRepository(VertexERPDbContext repositoryContext) : base(repositoryContext)
        {

        }

    }
}
