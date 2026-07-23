using VertexERP.Domain.Repositories;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using VertexERP.Domain.Entities;
using VertexERP.Domain.Enum;
using VertexERP.Domain.Response;

namespace VertexERP.Domain.Repositories
{
    public class EmployeeLeaveRepository : RepositoryBase<EmployeeLeave>, IEmployeeLeaveRepository
    {
        private readonly VertexERPDbContext _context;
        public EmployeeLeaveRepository(VertexERPDbContext repositoryContext) : base(repositoryContext)
        {
            _context = repositoryContext;
        }
        public async Task<EmployeeLeaveResponseDetailDto> GetEmployeeLeavesAsync(
        string filterQuery = null,
        LeaveStatus? leaveStatus = null,
        DateTime? specificDate = null,
        int pageSize = 10,
        int pageCount = 1)
        {
            try
            {
                int offset = (pageCount - 1) * pageSize;
                var sqlQuery = @"
                  WITH LeaveDates AS (
                            SELECT 
                                eld.EmployeeLeaveId,
                                MAX(eld.Date) AS LatestDate
                            FROM 
                                EmployeeLeaveDates eld
                            GROUP BY 
                                eld.EmployeeLeaveId
                        )
                        SELECT
                            el.[Id] AS LeaveId,
                            el.[TotalDays],
                            u.[FullName],
                            ISNULL(dept.[DepartmentName], 'N/A') AS DepartmentType,
                            lt.[Name] AS LeaveType,
                            el.[CreatedOn],
                            ell.[LeaveStatus],
                            el.[EmployeeId] as EmployeeId,
                            ISNULL(actionUser.[FullName], 'N/A') AS ActionByName,
                            el.HalfDayShift,
                            CASE 
                                WHEN el.HalfDayShift = 1 THEN 'First Half'
                                WHEN el.HalfDayShift = 2 THEN 'Second Half'
                                ELSE NULL
                            END AS HalfDayShiftName
                        FROM
                            [EmployeeLeaves] el
                        INNER JOIN
                            [Employees] e ON el.[EmployeeId] = e.[Id]
                        INNER JOIN
                            [AspNetUsers] u ON e.[UserId] = u.[Id]
                        LEFT JOIN
                            [Department] dept ON e.[DepartmentId] = dept.[Id]
                        LEFT JOIN (
                            SELECT 
                                LeaveId, 
                                LeaveStatus, 
                                ActionById,
                                ROW_NUMBER() OVER (PARTITION BY LeaveId ORDER BY Id DESC) AS RowNum
                            FROM 
                                EmployeeLeaveLogs
                        ) ell ON el.Id = ell.LeaveId AND ell.RowNum = 1 
                        LEFT JOIN
                            [Employees] Employee ON ell.[ActionById] = Employee.[Id]
                        LEFT JOIN
                            [AspNetUsers] actionUser ON Employee.[UserId] = actionUser.[Id]
                        LEFT JOIN
                            [LeaveTypes] lt ON el.[LeaveTypeId] = lt.[Id]
                        INNER JOIN 
                            LeaveDates ld ON el.Id = ld.EmployeeLeaveId
                        WHERE
                            (@filterQuery IS NULL OR el.[LeaveReason] LIKE @filterQuery)
                            AND (
                                (@specificDate IS NOT NULL AND CAST(@specificDate AS DATE) = CAST(ld.[LatestDate] AS DATE))
                                OR
                                (@specificDate IS NULL AND CAST(ld.[LatestDate] AS DATE) >= CAST(GETDATE() AS DATE))
                            )
                            AND (@leaveStatus IS NULL OR el.[Status] = @leaveStatus)
                        ORDER BY
                            el.[CreatedOn] DESC
                        OFFSET @offset ROWS FETCH NEXT @pageSize ROWS ONLY;
                    ";
                var parameters = new List<SqlParameter>
                    {
                    new SqlParameter("@filterQuery", string.IsNullOrEmpty(filterQuery) ? (object)DBNull.Value : $"%{filterQuery}%"),
                    new SqlParameter("@specificDate", specificDate.HasValue ? (object)specificDate.Value.Date : DBNull.Value),
                    new SqlParameter("@leaveStatus", leaveStatus.HasValue ? (object)leaveStatus.Value : DBNull.Value),
                    new SqlParameter("@offset", offset),
                    new SqlParameter("@pageSize", pageSize)
                    };

                var employeeLeaves = await _context.Database
                    .SqlQueryRaw<EmployeeLeaveResponseModel>(sqlQuery, parameters.ToArray())
                    .ToListAsync();

                var countStatusQuery = @"
                WITH LeaveDates AS (
                    SELECT 
                        eld.EmployeeLeaveId,
                        MAX(eld.Date) AS LatestDate
                    FROM 
                        EmployeeLeaveDates eld
                    GROUP BY 
                        eld.EmployeeLeaveId
                )
                SELECT 
                    el.[Status],
                    COUNT(*) AS Count
                FROM
                    [EmployeeLeaves] el
                INNER JOIN 
                    LeaveDates ld ON el.Id = ld.EmployeeLeaveId
                WHERE
                    (@filterQuery IS NULL OR el.[LeaveReason] LIKE @filterQuery)
                    AND (
                        (@specificDate IS NOT NULL AND CAST(@specificDate AS DATE) = CAST(ld.[LatestDate] AS DATE))
                        OR
                        (@specificDate IS NULL AND CAST(ld.[LatestDate] AS DATE) >= CAST(GETDATE() AS DATE))
                    )
                    AND (@leaveStatus IS NULL OR el.[Status] = @leaveStatus)
                GROUP BY
                    el.[Status];


";

                var countParameters = new List<SqlParameter>
                {
                    new SqlParameter("@filterQuery", string.IsNullOrEmpty(filterQuery) ? (object)DBNull.Value : $"%{filterQuery}%"),
                    new SqlParameter("@specificDate", specificDate.HasValue ? (object)specificDate.Value.Date : DBNull.Value),
                    new SqlParameter("@leaveStatus", leaveStatus.HasValue ? (object)leaveStatus.Value : DBNull.Value),
                };

                var leaveStatusCounts = await _context.Database
                    .SqlQueryRaw<LeaveStatusCountResult>(countStatusQuery, countParameters.ToArray())
                    .ToListAsync();

                var statusCountsDict = leaveStatusCounts.ToDictionary(x => x.Status, x => x.Count);

                var totalCount = employeeLeaves.Count;

                return new EmployeeLeaveResponseDetailDto()
                {
                    EmployeeDetailResponse = employeeLeaves,
                    TotalCount = totalCount,
                    LeaveStatusCounts = statusCountsDict
                };
                    //(employeeLeaves, totalCount, statusCountsDict);
            }
            catch (Exception ex)
            {
                throw;
            }
        }




        public async Task<IEnumerable<EmployeeLeave>> GetPendingLeavesForEmployee(int employeeId)
        {
            return await _context.Set<EmployeeLeave>()
                .Where(leave => leave.EmployeeId == employeeId && leave.Status == LeaveStatus.Pending)
                .Include(leave=> leave.EmployeeLeaveDates)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<IEnumerable<EmployeeLeave>> GetApprovedLeavesForEmployee(int employeeId)
        {
            return await _context.Set<EmployeeLeave>()
                .Where(leave => leave.EmployeeId == employeeId && leave.Status == LeaveStatus.Approved)
                .Include(leave=> leave.EmployeeLeaveDates)
                .AsNoTracking()
                .ToListAsync();
        }
        public async Task<bool> CheckLeaveTypeExists(int leaveTypeId)
        {
            return await _context.Set<LeaveType>().AnyAsync(lt => lt.Id == leaveTypeId);
        }
        public async Task<decimal> GetTotalLeaveTaken(int employeeId, int leaveTypeId, DateOnly fiscalYearStartDate, DateOnly fiscalYearEndDate)
        {


            var approvedLeaves =  await _context.EmployeeLeaves
                .Where(leave => leave.EmployeeId == employeeId
                                && leave.LeaveTypeId == leaveTypeId
                                && leave.Status == LeaveStatus.Approved
                                && leave.EmployeeLeaveDates.Any(eld => eld.Date >= fiscalYearStartDate && eld.Date <= fiscalYearEndDate))
                .SumAsync(leave => leave.TotalDays);


            return approvedLeaves;
        }


    }
}
