using VertexERP.Domain.Repositories;
using VertexERP.Domain.Entities;

namespace VertexERP.Domain.Repositories
{
    public class VacancyReferralRepository : RepositoryBase<VacancyReferall>, IVacancyReferralRepository
    {
        public VacancyReferralRepository(VertexERPDbContext repositoryContext) : base(repositoryContext)
        {

        }
    }

}

