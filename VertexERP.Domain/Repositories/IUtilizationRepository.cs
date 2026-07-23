using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VertexERP.Domain.Entities;
using VertexERP.Domain.Response;

namespace VertexERP.Domain.Repositories
{
    public interface IUtilizationRepository : IRepositoryBase<Utilization>
    {
        Task<List<Utilization>> GetUtilizationsByProjectId(int projectId);
        Task<List<UtilizationResponseDto>> GetEmployeesByProject(int projectId);
        Task<List<ProjectResponseDto>> GetProjectsByEmployee(int employeeId);
    }
}
