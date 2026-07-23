using VertexERP.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using VertexERP.Domain.Entities;

namespace VertexERP.Domain.Repositories
{
    public class EmployeeLeaveLogRepository : RepositoryBase<EmployeeLeaveLog>, IEmployeeLeaveLogRepository
    {
        private readonly VertexERPDbContext _repositoryContext;

        public EmployeeLeaveLogRepository(VertexERPDbContext repositoryContext) : base(repositoryContext)
        {
            this._repositoryContext = repositoryContext;
        }

        public async Task<IEnumerable<EmployeeLeaveLog>> GetLogsForLeaveAsync(int leaveId)
        {
            return await _repositoryContext.EmployeeLeaveLogs
                .Where(l => l.LeaveId == leaveId)
                .ToListAsync(); 
        }

    }
}
