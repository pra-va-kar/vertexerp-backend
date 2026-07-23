using VertexERP.Domain.Entities;

namespace VertexERP.Domain.Repositories
{
    public class EmployeeExitFeedbackDetailRepository(VertexERPDbContext _context) : RepositoryBase<EmployeeExitFeedbackDetail>(_context), IEmployeeExitFeedbackDetailRepository
    {
    }
}
