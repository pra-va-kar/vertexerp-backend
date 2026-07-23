using VertexERP.Domain.Repositories;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VertexERP.Domain.Entities;
using VertexERP.Domain.Response;

namespace VertexERP.Domain.Repositories
{
    public class AttendanceRepository : RepositoryBase<Attendance>, IAttendanceRepository
    {
        private readonly VertexERPDbContext _context;

        public AttendanceRepository(VertexERPDbContext context) : base(context)
        {
            this._context = context;
        }
        public async Task<(List<EmployeeAttendanceResponse> Employees, int TotalCount)> GetEmployeesAttendanceAsync(
        DateOnly filterDate,
        string? filterQuery = null,
        int? pageSize = 10,
        int? pageCount = 1)
        {
            try
            {
                int? offset = (pageCount - 1) * pageSize;

                var sqlQuery = @"
                        SELECT DISTINCT
                            e.[Id] AS EmployeeId,
                            u.[FullName],
                            a.[PunchInTime],  
                            a.[PunchOutTime],
                            ISNULL(d.[Type], 'N/A') AS Designation,
                            ISNULL(dept.[DepartmentName], 'N/A') AS DepartmentType,
                            CASE 
                                WHEN a.[PunchInTime] IS NULL THEN 'Absent' 
                                ELSE 'Present' 
                            END AS Status
                        FROM
                            [Employees] e 
                        INNER JOIN
                            [AspNetUsers] u ON e.[UserId] = u.[Id]
                        LEFT JOIN
                            [Attendance] a ON a.[EmployeeId] = e.[Id]
                            AND (@filterDate IS NULL OR a.[PunchInTime] IS NULL OR CAST(a.[PunchInTime] AS DATE) = @filterDate)
                        LEFT JOIN
                            [Designations] d ON e.[DesignationId] = d.[Id]
                        LEFT JOIN
                            [Department] dept ON e.[DepartmentId] = dept.[Id]
                        WHERE
                            u.[IsActive] = 1
                            AND (@filterQuery IS NULL OR 
                                 (LOWER(u.[FullName]) LIKE LOWER(@filterQuery) OR 
                                  LOWER(u.[Email]) LIKE LOWER(@filterQuery) OR 
                                  LOWER(d.[Type]) LIKE LOWER(@filterQuery) OR 
                                  LOWER(dept.[DepartmentName]) LIKE LOWER(@filterQuery)))
                        ORDER BY 
                            e.[Id] DESC
                        OFFSET @offset ROWS FETCH NEXT @pageSize ROWS ONLY;
                    ";

                var parameters = new List<SqlParameter>
                {
                    new SqlParameter("@filterQuery", string.IsNullOrEmpty(filterQuery) ? (object)DBNull.Value : $"%{filterQuery}%"),
                    new SqlParameter("@filterDate", filterDate.ToDateTime(new TimeOnly(0, 0))), // Convert DateOnly to DateTime
                    new SqlParameter("@offset", offset),
                    new SqlParameter("@pageSize", pageSize)
                };

                var employees = await _context.Database
                    .SqlQueryRaw<EmployeeAttendanceResponse>(sqlQuery, parameters.ToArray())
                    .ToListAsync();

                var countQuery = @"
                        SELECT COUNT(DISTINCT e.[Id]) AS TotalCount
                        FROM
                            [Attendance] a
                        INNER JOIN
                            [Employees] e ON a.[EmployeeId] = e.[Id]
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
                                  LOWER(d.[Type]) LIKE LOWER(@filterQuery) OR 
                                  LOWER(dept.[DepartmentName]) LIKE LOWER(@filterQuery)))
                            AND CAST(a.[PunchInTime] AS DATE) = @filterDate 
                    ";


                var countParameters = new List<SqlParameter>
                    {
                        new SqlParameter("@filterQuery", string.IsNullOrEmpty(filterQuery) ? (object)DBNull.Value : $"%{filterQuery}%"),
                        new SqlParameter("@filterDate", filterDate.ToDateTime(new TimeOnly(0, 0)))
                    };

                var totalCountResult = await _context.Database
                    .SqlQueryRaw<CountResult>(countQuery, countParameters.ToArray())
                    .FirstOrDefaultAsync();

                int totalCount = totalCountResult?.TotalCount ?? 0;

                return (employees, totalCount);
            }
            catch (Exception ex)
            {
                throw new Exception("Error occurred while fetching employee attendance", ex);
            }
        }
        public async Task<Attendance?> GetAttendanceByEmployeeAndDateAsync(int employeeId, DateTime date)
        {
            return await _context.Attendance
                .FirstOrDefaultAsync(a => a.EmployeeId == employeeId &&
                                          a.PunchInTime.HasValue &&
                                          a.PunchInTime.Value.Date == date);
        }

    }
}

