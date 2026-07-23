using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using VertexERP.Domain.Entities;
using VertexERP.Domain.Response;

namespace VertexERP.Domain.Repositories
{
    public class AttendanceRequestRepository : RepositoryBase<AttendanceAdjustmentRequest>, IAttendanceRequestRepository
    {
        private readonly VertexERPDbContext _context;

        public AttendanceRequestRepository(VertexERPDbContext context) : base(context)
        {
           _context = context;
        }
        public async Task<AssetRequestPagedList<FilterAttendanceRequestResponse>> FilterMyRequests(BaseFilter filter, int employeeId, int? status = null)
        {
            try
            {
                var pageNumberParam = new SqlParameter("@PageNumber", SqlDbType.Int) { Value = filter.PageNumber };
                var pageSizeParam = new SqlParameter("@PageSize", SqlDbType.Int) { Value = filter.PageSize };
                var employeeIdParam = new SqlParameter("@EmployeeId", SqlDbType.Int) { Value = employeeId };
                var searchTermParam = new SqlParameter("@SearchTerm", SqlDbType.NVarChar)
                {
                    Value = string.IsNullOrWhiteSpace(filter.SearchTerm) ? DBNull.Value : filter.SearchTerm
                };
                var statusParam = new SqlParameter("@Status", SqlDbType.Int)
                {
                    Value = status ?? (object)DBNull.Value
                };


                var approvedCountQuery = @"
                    SELECT COUNT(*) AS ApprovedCount
                    FROM AttendanceAdjustmentRequests ar
                    WHERE ar.Status = 1
                      AND ar.EmployeeId = @EmployeeId
                      AND ar.UpdatedOn >= DATEADD(HOUR, -24, GETDATE())";

                var approvedCount = _context.Database.SqlQueryRaw<CountResult>(approvedCountQuery, employeeIdParam).AsEnumerable().FirstOrDefault();

                var rejectedCountQuery = @"
                    SELECT COUNT(*) AS RejectedCount
                    FROM AttendanceAdjustmentRequests ar
                    WHERE ar.Status = 2 
                        AND ar.EmployeeId = @EmployeeId
                        AND ar.UpdatedOn >= DATEADD(HOUR, -24, GETDATE())";
                var rejectedCount = _context.Database
                    .SqlQueryRaw<CountResult>(rejectedCountQuery, employeeIdParam)
                    .AsEnumerable()
                    .FirstOrDefault();

                var pendingCountQuery = @"
                    SELECT COUNT(*) AS PendingCount
                    FROM AttendanceAdjustmentRequests ar
                    WHERE ar.EmployeeId = @EmployeeId
                       AND ar.Status = 0";
                var pendingCount = _context.Database
                    .SqlQueryRaw<CountResult>(pendingCountQuery, employeeIdParam)
                    .AsEnumerable()
                    .FirstOrDefault()
                    ;
                var totalRecordsQuery = @"
                        SELECT COUNT(*) AS TotalRecords
                        FROM AttendanceAdjustmentRequests ar
                                  INNER JOIN Employees eRequester ON ar.EmployeeId = eRequester.Id
                                  INNER JOIN AspNetUsers uaRequester ON eRequester.UserId = uaRequester.Id
                                  LEFT JOIN Employees eApprover ON ar.ApproverId = eApprover.Id
                                  LEFT JOIN AspNetUsers uaApprover ON eApprover.UserId = uaApprover.Id
                                  WHERE 
                                      (@SearchTerm IS NULL OR uaRequester.FullName LIKE '%' + @SearchTerm + '%')
                                       AND ar.EmployeeId = @EmployeeId
                                      AND (
                                (@Status = 0 AND ar.Status = 0) 
                                OR (@Status IS NULL)  -- Allow all statuses when @Status is NULL
                                OR (@Status IS NOT NULL AND @Status <> 0 AND ar.Status = @Status)
                            )
                    ";

                var totalRecords = _context.Database.SqlQueryRaw<CountResult>(totalRecordsQuery, employeeIdParam, searchTermParam, statusParam)
                    .AsEnumerable()
                    .FirstOrDefault();

                int totalCount = totalRecords?.TotalCount ?? 0;
                int offset = (filter.PageNumber - 1) * filter.PageSize;
                var sqlQuery = @"
                               WITH FilteredAttendanceRequests AS (
                                  SELECT 
                                      ar.Id,
                                      eRequester.Id AS EmployeeId,
                                      uaRequester.FullName AS EmployeeName,
                                      ar.Date,
                                      ar.PunchInTime,
                                      ar.PunchOutTime,
                                      ar.Reason,
                                      ar.ApproverId,
                                      uaApprover.FullName AS ApproverName,
                                      ar.ApprovalRemarks,
                                      ar.Status,
                                      CASE ar.[Status] 
                                          WHEN 0 THEN 'Pending' 
                                          WHEN 1 THEN 'Approved' 
                                          WHEN 2 THEN 'Rejected'
                                          WHEN 3 THEN 'Cancelled'
                                          WHEN 4 THEN 'Edited'
                                          ELSE NULL 
                                      END AS [StatusName]
                                  FROM AttendanceAdjustmentRequests ar
                                  INNER JOIN Employees eRequester ON ar.EmployeeId = eRequester.Id
                                  INNER JOIN AspNetUsers uaRequester ON eRequester.UserId = uaRequester.Id
                                  LEFT JOIN Employees eApprover ON ar.ApproverId = eApprover.Id
                                  LEFT JOIN AspNetUsers uaApprover ON eApprover.UserId = uaApprover.Id
                                  WHERE 
                                      (@SearchTerm IS NULL OR uaRequester.FullName LIKE '%' + @SearchTerm + '%')
                                       AND ar.EmployeeId = @EmployeeId
                                      AND (
                                            (@Status = 0 AND ar.Status = 0) 
                                            OR ((@Status IS NULL) AND (ar.Status = 0 OR ar.UpdatedOn >= DATEADD(HOUR, -24, GETDATE())))
                                            OR (@Status IS NOT NULL AND @Status <> 0 AND ar.Status = @Status AND ar.UpdatedOn >= DATEADD(HOUR, -24, GETDATE()))
                                        )
                                 )
                    SELECT 
                        * 
                    FROM 
                        FilteredAttendanceRequests
                    ORDER BY 
                        Id DESC
                    OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;
                    ";


                var parameters = new List<SqlParameter>
                    {
                        new SqlParameter("@SearchTerm", string.IsNullOrEmpty(filter.SearchTerm) ? (object)DBNull.Value : filter.SearchTerm),
                        new SqlParameter("@Status", status ?? (object)DBNull.Value),
                        new SqlParameter("@Offset", offset),
                        new SqlParameter("@EmployeeId", employeeId),
                        new SqlParameter("@PageSize", filter.PageSize)
                    };

                var myRequests = await _context.Database
                    .SqlQueryRaw<FilterAttendanceRequestResponse>(sqlQuery, parameters.ToArray())
                    .ToListAsync();

                return new AssetRequestPagedList<FilterAttendanceRequestResponse>(
                    myRequests.ToList(), myRequests.Count(), filter.PageNumber, filter.PageSize, approvedCount.TotalCount, rejectedCount.TotalCount, pendingCount.TotalCount);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<AssetRequestPagedList<FilterAttendanceRequestResponse>> FilterMyApprovals(BaseFilter filter, int employeeId, List<string> roles, int? status = null)
        {
            try
            {
                var pageNumberParam = new SqlParameter("@PageNumber", SqlDbType.Int) { Value = filter.PageNumber };
                var pageSizeParam = new SqlParameter("@PageSize", SqlDbType.Int) { Value = filter.PageSize };
                var employeeIdParam = new SqlParameter("@EmployeeId", SqlDbType.NVarChar) { Value = employeeId };
                var roleString = string.Join(",", roles);
                var roleParam = new SqlParameter("@Role", SqlDbType.NVarChar)
                {
                    Value = string.IsNullOrWhiteSpace(roleString) ? DBNull.Value : roleString
                };
                var searchTermParam = new SqlParameter("@SearchTerm", SqlDbType.NVarChar)
                {
                    Value = string.IsNullOrWhiteSpace(filter.SearchTerm) ? DBNull.Value : filter.SearchTerm
                };
                var statusParam = new SqlParameter("@Status", SqlDbType.Int)
                {
                    Value = status ?? (object)DBNull.Value
                };


                var approvedCountQuery = @"
                            SELECT COUNT(*) AS ApprovedCount
                            FROM AttendanceAdjustmentRequests ar
                            INNER JOIN Employees eRequester ON ar.EmployeeId = eRequester.Id
                            INNER JOIN AspNetUsers uaRequester ON eRequester.UserId = uaRequester.Id
                            INNER JOIN AspNetUserRoles ur ON uaRequester.Id = ur.UserId
                            INNER JOIN AspNetRoles r ON ur.RoleId = r.Id
                            WHERE 
                                ar.EmployeeId <> @EmployeeId
                                AND r.Name IN (SELECT value FROM STRING_SPLIT(@Role, ','))
                                AND ar.Status = 1
                                AND ar.UpdatedOn >= DATEADD(HOUR, -24, GETDATE())
                        ";
                var approvedCount = _context.Database.SqlQueryRaw<CountResult>(approvedCountQuery, employeeIdParam, roleParam).AsEnumerable().FirstOrDefault();

                var rejectedCountQuery = @"
                            SELECT COUNT(*) AS RejectedCount
                            FROM AttendanceAdjustmentRequests ar
                            INNER JOIN Employees eRequester ON ar.EmployeeId = eRequester.Id
                            INNER JOIN AspNetUsers uaRequester ON eRequester.UserId = uaRequester.Id
                            INNER JOIN AspNetUserRoles ur ON uaRequester.Id = ur.UserId
                            INNER JOIN AspNetRoles r ON ur.RoleId = r.Id
                            WHERE 
                                ar.EmployeeId <> @EmployeeId
                                AND r.Name IN (SELECT value FROM STRING_SPLIT(@Role, ','))
                                AND ar.Status = 2
                                AND ar.UpdatedOn >= DATEADD(HOUR, -24, GETDATE())
                        ";
                var rejectedCount = _context.Database
                    .SqlQueryRaw<CountResult>(rejectedCountQuery, employeeIdParam, roleParam)
                    .AsEnumerable()
                    .FirstOrDefault();

                var pendingCountQuery = @"
                            SELECT COUNT(*) AS PendingCount
                            FROM AttendanceAdjustmentRequests ar
                            INNER JOIN Employees eRequester ON ar.EmployeeId = eRequester.Id
                            INNER JOIN AspNetUsers uaRequester ON eRequester.UserId = uaRequester.Id
                            INNER JOIN AspNetUserRoles ur ON uaRequester.Id = ur.UserId
                            INNER JOIN AspNetRoles r ON ur.RoleId = r.Id
                            WHERE 
                                ar.EmployeeId <> @EmployeeId
                                AND r.Name IN (SELECT value FROM STRING_SPLIT(@Role, ','))
                                AND (ar.Status = 0 OR ar.Status = 4)
                        ";
                var pendingCount = _context.Database
                    .SqlQueryRaw<CountResult>(pendingCountQuery, employeeIdParam, roleParam)
                    .AsEnumerable()
                    .FirstOrDefault()
                    ;
                var totalRecordsQuery = @"
                        SELECT COUNT(*) AS TotalRecords
                        FROM AttendanceAdjustmentRequests ar
                        INNER JOIN Employees eRequester ON ar.EmployeeId = eRequester.Id
                        INNER JOIN AspNetUsers uaRequester ON eRequester.UserId = uaRequester.Id
                        INNER JOIN AspNetUserRoles ur ON uaRequester.Id = ur.UserId
                        INNER JOIN AspNetRoles r ON ur.RoleId = r.Id
                        WHERE 
                            (@SearchTerm IS NULL OR uaRequester.FullName LIKE '%' + @SearchTerm + '%')
                            AND ar.EmployeeId <> @EmployeeId
                            AND r.Name IN (SELECT value FROM STRING_SPLIT(@Role, ',')) 
                            AND (
                                (@Status = 0 AND ar.Status = 0) 
                                OR (@Status IS NULL)  -- Allow all statuses when @Status is NULL
                                OR (@Status IS NOT NULL AND @Status <> 0 AND ar.Status = @Status)
                            )
                    ";

                var totalRecords = _context.Database.SqlQueryRaw<CountResult>(totalRecordsQuery, employeeIdParam, roleParam, searchTermParam, statusParam)
                    .AsEnumerable()
                    .FirstOrDefault();

                int totalCount = totalRecords?.TotalCount ?? 0;
                int offset = (filter.PageNumber - 1) * filter.PageSize;
                var sqlQuery = @"
                               WITH FilteredAttendanceRequests AS (
                                  SELECT 
                                      ar.Id,
                                      eRequester.Id AS EmployeeId,
                                      uaRequester.FullName AS EmployeeName,
                                      ar.Date,
                                      ar.PunchInTime,
                                      ar.PunchOutTime,
                                      ar.Reason,
                                      ar.ApproverId,
                                      uaApprover.FullName AS ApproverName,
                                      ar.ApprovalRemarks,
                                      ar.Status,
                                      CASE ar.[Status] 
                                          WHEN 0 THEN 'Pending' 
                                          WHEN 1 THEN 'Approved' 
                                          WHEN 2 THEN 'Rejected'
                                          WHEN 3 THEN 'Cancelled'
                                          WHEN 4 THEN 'Edited'
                                          ELSE NULL 
                                      END AS [StatusName]
                                  FROM AttendanceAdjustmentRequests ar
                                  INNER JOIN Employees eRequester ON ar.EmployeeId = eRequester.Id
                                  INNER JOIN AspNetUsers uaRequester ON eRequester.UserId = uaRequester.Id
                                  LEFT JOIN Employees eApprover ON ar.ApproverId = eApprover.Id
                                  LEFT JOIN AspNetUsers uaApprover ON eApprover.UserId = uaApprover.Id
                                  INNER JOIN AspNetUserRoles ur ON uaRequester.Id = ur.UserId -- Join to get user roles
                                  INNER JOIN AspNetRoles r ON ur.RoleId = r.Id -- Join to get role details
                                  WHERE 
                                        (@SearchTerm IS NULL OR uaRequester.FullName LIKE '%' + @SearchTerm + '%')
                                        AND ar.EmployeeId <> @EmployeeId
                                        AND ar.Status <> 3
                                        AND r.Name IN (SELECT value FROM STRING_SPLIT(@Role, ',')) 
                                        AND (
                                            (@Status = 0 AND (ar.Status = 0 OR ar.Status = 4)) 
                                            OR ((@Status IS NULL) AND (ar.Status = 0 OR ar.UpdatedOn >= DATEADD(HOUR, -24, GETDATE())))
                                            OR (@Status IS NOT NULL AND @Status <> 0 AND ar.Status = @Status AND ar.UpdatedOn >= DATEADD(HOUR, -24, GETDATE()))
                                        )
                                 )
                    SELECT * FROM FilteredAttendanceRequests ORDER BY Id DESC OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;
                    ";

                var parameters = new List<SqlParameter>
                    {
                        new SqlParameter("@SearchTerm", string.IsNullOrEmpty(filter.SearchTerm) ? (object)DBNull.Value : filter.SearchTerm),
                        new SqlParameter("@Status", status ?? (object)DBNull.Value),
                        new SqlParameter("@Offset", offset),
                        new SqlParameter("@EmployeeId", employeeId),
                         new SqlParameter("@Role", string.IsNullOrWhiteSpace(roleString) ? (object)DBNull.Value : roleString),
                        new SqlParameter("@PageSize", filter.PageSize)
                    };
                var myApprovals = await _context.Database
                    .SqlQueryRaw<FilterAttendanceRequestResponse>(sqlQuery, parameters.ToArray())
                    .ToListAsync();
                return new AssetRequestPagedList<FilterAttendanceRequestResponse>(
                    myApprovals.ToList(), totalCount, filter.PageNumber, filter.PageSize, approvedCount.TotalCount, rejectedCount.TotalCount, pendingCount.TotalCount);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
