using VertexERP.Domain.Entities;

namespace VertexERP.Domain.Repositories
{
    public class EmployeeExitFeedbackRepository(VertexERPDbContext _context) : RepositoryBase<EmployeeExitFeedback>(_context), IEmployeeExitFeedbackRepository
    {
    }
}
