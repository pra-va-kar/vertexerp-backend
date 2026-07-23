using VertexERP.Domain.Repositories;
using VertexERP.Domain.Entities;

namespace VertexERP.Domain.Repositories
{
    public class VacancyRepository : RepositoryBase<Vacancy>, IVacancyRepository
    {
        public VacancyRepository(VertexERPDbContext repositoryContext) : base(repositoryContext)
        {

        }
    }
}
