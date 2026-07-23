using VertexERP.Domain.Repositories;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using VertexERP.Domain;
using VertexERP.Domain.Entities;
using VertexERP.Domain.Response;

public class EmployeeRepository : RepositoryBase<Employee>, IEmployeeRepository
{
    private readonly VertexERPDbContext _context;
    private readonly ILogger<EmployeeRepository> _logger;

    public EmployeeRepository(VertexERPDbContext repositoryContext, VertexERPDbContext context, ILogger<EmployeeRepository> logger) : base(repositoryContext)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<EmployeeDetailResponseDto> GetEmployeesAsync(
        string filterQuery = null,
        int pageSize = 10,
        int pageCount = 1)
    {
        try
        {
            int offset = (pageCount - 1) * pageSize;

            var sqlQuery = @"
            WITH FilteredEmployees AS (
                SELECT 
                    e.[Id] AS EmpId,
                    e.[BankBranch] as BranchName,
                    e.[EmployeeType],
                    u.[Id] AS EmpCode,
                    u.[FullName] AS EmpName,
                    u.[Email],
                    u.[PhoneNumber] AS Mobile,
                    ISNULL(d.[Type], 'N/A') AS Designation,
                    ISNULL(dept.[DepartmentName], 'N/A') AS Department,
                    ISNULL(leadUser.[FullName], 'N/A') AS TeamLead,
                    ISNULL(ws.[Name], 'N/A') AS WorkShift,
                    CASE 
                        WHEN e.[EmployeeType] = 1 THEN 'PartTime'
                        WHEN e.[EmployeeType] = 2 THEN 'FullTime'
                        WHEN e.[EmployeeType] = 3 THEN 'Contract'
                        ELSE 'N/A'
                    END AS EmploymentType
                FROM 
                    [Employees] e
                INNER JOIN 
                    [AspNetUsers] u ON e.[UserId] = u.[Id]
                LEFT JOIN 
                    [Designations] d ON e.[DesignationId] = d.[Id]
                LEFT JOIN 
                    [Department] dept ON e.[DepartmentId] = dept.[Id]
                LEFT JOIN 
                    [Supervisors] sup ON e.[Id] = sup.[EmployeeId]
                LEFT JOIN 
                    [Employees] supervisorEmployee ON sup.[SupervisorId] = supervisorEmployee.[Id]
                LEFT JOIN 
                    [AspNetUsers] leadUser ON supervisorEmployee.[UserId] = leadUser.[Id]
                LEFT JOIN 
                    [WorkShifts] ws ON ws.Id = e.[WorkshiftId]
                WHERE 
                    u.[IsActive] = 1
                    AND (@filterQuery IS NULL OR 
                         (LOWER(u.[FullName]) LIKE LOWER(@filterQuery) OR 
                          LOWER(u.[Email]) LIKE LOWER(@filterQuery) OR 
                          LOWER(u.[PhoneNumber]) LIKE LOWER(@filterQuery) OR
                          LOWER(d.[Type]) LIKE LOWER(@filterQuery) OR
                          LOWER(dept.[DepartmentName]) LIKE LOWER(@filterQuery)))
            )
            SELECT 
                * 
            FROM 
                FilteredEmployees
            ORDER BY 
                EmpId DESC
            OFFSET @offset ROWS FETCH NEXT @pageSize ROWS ONLY;
        ";

            var parameters = new List<SqlParameter>
        {
            new SqlParameter("@filterQuery", string.IsNullOrEmpty(filterQuery) ? (object)DBNull.Value : $"%{filterQuery}%"),
            new SqlParameter("@offset", offset),
            new SqlParameter("@pageSize", pageSize)
        };

            var employees =  _context.Database
                .SqlQueryRaw<EmployeeResponse>(sqlQuery, parameters.ToArray())
                .AsEnumerable() 
                .ToList();

            var countQuery = @"
            WITH FilteredEmployees AS (
                SELECT 
                    e.[Id] AS EmpId
                FROM 
                    [Employees] e
                INNER JOIN 
                    [AspNetUsers] u ON e.[UserId] = u.[Id]
                LEFT JOIN 
                    [Designations] d ON e.[DesignationId] = d.[Id]
                LEFT JOIN 
                    [Department] dept ON e.[DepartmentId] = dept.[Id]
                WHERE 
                    u.[IsActive] = 1
                    AND (@filterQuery IS NULL OR 
                         (LOWER(u.[FullName]) LIKE LOWER(@filterQuery) OR 
                          LOWER(u.[Email]) LIKE LOWER(@filterQuery) OR 
                          LOWER(u.[PhoneNumber]) LIKE LOWER(@filterQuery) OR
                          LOWER(d.[Type]) LIKE LOWER(@filterQuery) OR
                          LOWER(dept.[DepartmentName]) LIKE LOWER(@filterQuery)))
            )
            SELECT COUNT(DISTINCT EmpId) AS TotalCount
            FROM FilteredEmployees;
        ";

            var countParameters = new List<SqlParameter>
        {
            new SqlParameter("@filterQuery", string.IsNullOrEmpty(filterQuery) ? DBNull.Value : $"%{filterQuery}%")
        };

            var totalCount = _context.Database
                .SqlQueryRaw<CountResult>(countQuery, countParameters.ToArray())
                .AsEnumerable()
                .FirstOrDefault();

            return new EmployeeDetailResponseDto()
            {
                Employees = employees,
                TotalCount = totalCount?.TotalCount ?? 0
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while fetching employees");
            throw;
        }
    }
    public async Task<List<Employee>> GetByEnrollNumbersAsync(IEnumerable<int> enrollNumbers)
    {
        if (enrollNumbers == null || !enrollNumbers.Any())
        {
            return new List<Employee>();
        }

        return await _context.Employees
            .Where(e => e.EnrollId.HasValue && enrollNumbers.Contains(e.EnrollId.Value)) 
            .ToListAsync();
    }

    public async Task<List<OrganizationChartResponseDto>> GetOrganizationChartAsync()
    {
        try
        {
            var sqlQuery = @"
                SELECT 
                e.Id AS EmployeeId,
                u.Email,
	            ef.FilePath AS Photo,
                u.FullName,
                ISNULL(d.Type, 'N/A') AS Designation,
                ISNULL(dept.DepartmentName, 'N/A') AS Department,
                s.SupervisorId
            FROM Employees e
            INNER JOIN AspNetUsers u ON e.UserId = u.Id
            LEFT JOIN Designations d ON e.DesignationId = d.Id
            LEFT JOIN Department dept ON e.DepartmentId = dept.Id
            LEFT JOIN Supervisors s ON e.Id = s.EmployeeId AND s.IsActive = 1
            LEFT JOIN EmployeeFiles ef ON ef.EmployeeId = e.Id AND ef.FileType = 15";

            var employees = await _context.Database
                .SqlQueryRaw<OrganizationChartResponseDto>(sqlQuery)
                .ToListAsync();

            return employees;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while fetching organization chart");
            throw;
        }
    }
}

