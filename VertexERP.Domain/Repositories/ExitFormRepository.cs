using VertexERP.Domain.Entities;

namespace VertexERP.Domain.Repositories
{
    public class ExitFormRepository(VertexERPDbContext _context) : RepositoryBase<ExitForm>(_context), IExitFormRepository 
    {

    }
}
