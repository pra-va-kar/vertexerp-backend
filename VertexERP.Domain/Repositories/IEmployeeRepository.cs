using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VertexERP.Domain.Entities;
using VertexERP.Domain.Response;

namespace VertexERP.Domain.Repositories
{
    public interface IEmployeeRepository : IRepositoryBase<Employee>
    {
        Task<EmployeeDetailResponseDto> GetEmployeesAsync(string filterQuery = null,  int pageSize = 10, int pageCount = 1);
        Task<List<Employee>> GetByEnrollNumbersAsync(IEnumerable<int> enrollNumbers);
        Task<List<OrganizationChartResponseDto>> GetOrganizationChartAsync();
    }
}
