using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using VertexERP.Common.CustomeExceptions;
using VertexERP.Domain.Entities;
using VertexERP.Domain.Response;

namespace VertexERP.Domain.Repositories
{
    public class UtilizationRepository : RepositoryBase<Utilization>, IUtilizationRepository
    {
        private readonly VertexERPDbContext _context;
        private readonly ILogger<UtilizationRepository> _logger;

        public UtilizationRepository(VertexERPDbContext context, ILogger<UtilizationRepository> logger) : base(context)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<List<Utilization>> GetUtilizationsByProjectId(int projectId)
        {
            return await _context.Utilizations
                .Include(u => u.Employee)
                .ThenInclude(e => e.User)
                .Where(u => u.ProjectId == projectId)
                .ToListAsync();
        }

        public async Task<List<UtilizationResponseDto>> GetEmployeesByProject(int projectId)
        {
            try
            {
                var sqlQuery = @$"
                     SELECT 
                     ut.EmployeeId AS EmployeeId,
                     us.FullName,
                     us.Email,
                     ISNULL(d.Type, 'N/A') AS Designation,
                     ISNULL(dept.DepartmentName, 'N/A') AS Department,
                     ut.PercentageAllocated AS Percentage,
                     ut.AssignedOn
                     FROM Utilizations ut
                     LEFT JOIN Employees e ON ut.EmployeeId = e.Id
                     INNER JOIN AspNetUsers us ON e.UserId = us.Id
                     LEFT JOIN Designations d ON e.DesignationId = d.Id
                     LEFT JOIN Department dept ON e.DepartmentId = dept.Id
                     WHERE ut.ReleasedOn is null AND ut.ProjectId = {projectId}";
                    
                var employees = await _context.Database
                                .SqlQueryRaw<UtilizationResponseDto>(sqlQuery)
                                .ToListAsync();

                return employees;
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "Error occured while fetching employee details from project.");
                throw;
            }
        }

        public async Task<List<ProjectResponseDto>> GetProjectsByEmployee(int employeeId)
        {
            try
            {
                var sqlQuery = @$"
                    SELECT 
                    p.ProjectName AS Project,
                    p.ProjectDescription AS Description,
                    p.ProjectStatus AS Status,
                    p.StartDate,
                    p.EndDate,
                    p.Remarks,
                    ut.AssignedOn,
                    ut.PercentageAllocated
                    FROM Utilizations ut
                    LEFT JOIN Projects p ON ut.ProjectId = p.Id
                    WHERE ut.ReleasedOn is null AND ut.EmployeeId = {employeeId}";

                var projects = await _context.Database
                .SqlQueryRaw<ProjectResponseDto>(sqlQuery)
                .ToListAsync();

                return projects;
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "Error occured while fetching the project details of employee.");
                throw;
            }
        }

    }
}
