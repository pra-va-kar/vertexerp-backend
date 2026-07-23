using VertexERP.Domain.Repositories;
using VertexERP.Domain.Entities;

namespace VertexERP.Domain.Repositories
{
    public class LeaveTypeRepository: RepositoryBase<LeaveType>, ILeaveTypeRepository
    {
        public LeaveTypeRepository(VertexERPDbContext context ): base(context)
        {

        }
    }
}
