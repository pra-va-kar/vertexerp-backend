using VertexERP.Domain.Repositories;
using VertexERP.Domain.Entities;

namespace VertexERP.Domain.Repositories
{
    public class LeaveManagementRepository : RepositoryBase<LeaveConfiguration>, ILeaveManagementRepository
    {
        public LeaveManagementRepository(VertexERPDbContext context) : base(context)
        {

        }
    }
}
