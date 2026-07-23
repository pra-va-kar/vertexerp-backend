using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VertexERP.Domain.Entities;
using VertexERP.Domain.Response;

namespace VertexERP.Domain.Repositories
{
    public interface IAttendanceRepository : IRepositoryBase<Attendance>
    {
        Task<(List<EmployeeAttendanceResponse> Employees, int TotalCount)> GetEmployeesAttendanceAsync(DateOnly filterDate, string? filterQuery = null,  int? pageSize = 10, int? pageCount = 1);
        Task<Attendance?> GetAttendanceByEmployeeAndDateAsync(int employeeId, DateTime date);
    }
}
