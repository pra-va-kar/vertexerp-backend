using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VertexERP.Domain.Entities;
using VertexERP.Domain.Enum;
using VertexERP.Domain.Response;

namespace VertexERP.Domain.Repositories
{
    public interface IEmployeeLeaveRepository : IRepositoryBase<EmployeeLeave>
    {
        Task<IEnumerable<EmployeeLeave>> GetPendingLeavesForEmployee(int employeeId);
        Task<IEnumerable<EmployeeLeave>> GetApprovedLeavesForEmployee(int employeeId);
        Task<bool> CheckLeaveTypeExists(int leaveTypeId);
        Task<EmployeeLeaveResponseDetailDto> GetEmployeeLeavesAsync(
        string filterQuery = null,
        LeaveStatus? leaveStatus = null,
        DateTime? specificDate = null,
        int pageSize = 10,
        int pageCount = 1);
        Task<decimal> GetTotalLeaveTaken(int employeeId, int leaveTypeId, DateOnly fiscalYearStartDate, DateOnly fiscalYearEndDate);


    }
}
