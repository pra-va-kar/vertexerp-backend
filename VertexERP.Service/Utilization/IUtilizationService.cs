using VertexERP.Domain.Response;

namespace VertexERP.Service.Utilization
{
    public interface IUtilizationService
    {
        Task<string> AddOrEditEmployees(int projectId, List<EmployeeAllocationDto> employeeAllocationDtos, string loggedInUserId, string? redirectionUrl);

        Task RemoveEmployee(int projectId, int employeeId, string loggedInUserId);

        Task<List<UtilizationResponseDto>> GetProjectEmployees(int projectId);

        Task<List<ProjectResponseDto>> GetEmployeeProjects(int employeeId);
    }
}
