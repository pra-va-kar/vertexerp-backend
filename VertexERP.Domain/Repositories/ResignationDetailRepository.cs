using VertexERP.Domain.Entities;

namespace VertexERP.Domain.Repositories
{
    public class ResignationDetailRepository(VertexERPDbContext _context) : RepositoryBase<ResignationDetail>(_context), IResignationDetailRepository 
    {

    }
}
