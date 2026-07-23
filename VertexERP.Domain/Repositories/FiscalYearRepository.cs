using VertexERP.Domain.Repositories;
using VertexERP.Domain.Entities;

namespace VertexERP.Domain.Repositories
{
    public class FiscalYearRepository : RepositoryBase<FiscalYear>, IFiscalYearRepository
    {
        public FiscalYearRepository(VertexERPDbContext context) : base(context)
        {

        }
        
    }
}
