using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VertexERP.Domain.Entities;

namespace VertexERP.Domain.Repositories
{
    public interface IEmployeeLeaveLogRepository : IRepositoryBase<EmployeeLeaveLog>
    {
        Task<IEnumerable<EmployeeLeaveLog>> GetLogsForLeaveAsync(int leaveId);

    }
}
