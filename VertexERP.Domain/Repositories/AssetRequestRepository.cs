using VertexERP.Domain.Entities;
using VertexERP.Domain.Response;
using VertexERP.Domain.Repositories;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace VertexERP.Domain.Repositories
{
    public class AssetRequestRepository : RepositoryBase<AssetRequest>, IAssetRequestRepository
    {
        private readonly VertexERPDbContext _VertexERPDbContext;
        public AssetRequestRepository(VertexERPDbContext VertexERPDbContext) : base(VertexERPDbContext)
        {
            _VertexERPDbContext = VertexERPDbContext;
        }

        public async Task<PagedList<FilterAssetResponseDto>> FilterMyRequest(BaseFilter filter, string? userId = null, int? status = null)
        {
            var pageNumberParam = new SqlParameter("@PageNumber", SqlDbType.Int) { Value = filter.PageNumber };
            var pageSizeParam = new SqlParameter("@PageSize", SqlDbType.Int) { Value = filter.PageSize };
            var userIdParam = new SqlParameter("@UserId", SqlDbType.NVarChar) { Value = userId ?? (object)DBNull.Value };
            var searchTermParam = new SqlParameter("@SearchTerm", SqlDbType.NVarChar) { Value = string.IsNullOrWhiteSpace(filter.SearchTerm) ? DBNull.Value : filter.SearchTerm };
            var statusParam = new SqlParameter("@Status", SqlDbType.Int) { Value = status ?? (object)DBNull.Value };

            var myRequests = await Task.FromResult(_VertexERPDbContext.Database
                .SqlQueryRaw<FilterAssetResponseDto>(@"
            SELECT 
                ar.Id, 
                a.Id AS AssetId, 
                a.[Name] AS AssetName,
                ar.RequestedOn, 
                ar.Quantity, 
                ar.RequestedQuantity,
                ar.Remarks, 
                ar.Approver AS ApproverId, 
                d.[DepartmentName] AS Department,
                de.[Type] as Designation,
                ua.[FullName] AS Approver, 
                ar.ApprovedOn, 
                ar.ApprovalRemarks, 
                ar.[Status] AS StatusId,
                a.Description,
                CASE ar.[Status] 
                    WHEN 0 THEN 'Pending' 
                    WHEN 1 THEN 'Forwarded' 
                    WHEN 2 THEN 'Approved' 
                    WHEN 3 THEN 'Declined' 
                    WHEN 4 THEN 'Returned' 
                    WHEN 5 THEN 'Cancelled'
                    ELSE NULL 
                END AS [StatusName],
                ur.[Email] AS RequestedByEmail,
                ur.FullName AS RequestedByFullName,
                CASE a.[Type] 
                    WHEN 1 THEN 'Fixed' 
                    WHEN 2 THEN 'Consumable' 
                    WHEN 3 THEN 'Service' 
                    ELSE NULL 
                END AS [AssetType],
                CASE a.[UnitType] 
                    WHEN 1 THEN 'Pieces' 
                    WHEN 2 THEN 'Dozen' 
                    WHEN 3 THEN 'Kilograms' 
                    WHEN 4 THEN 'Grams' 
                    WHEN 5 THEN 'Litres' 
                    WHEN 6 THEN 'Packs' 
                    WHEN 7 THEN 'Boxes' 
                    WHEN 8 THEN 'Bottles' 
                    WHEN 9 THEN 'Cartons' 
                    WHEN 10 THEN 'Packets' 
                    WHEN 11 THEN 'Jars' 
                    ELSE NULL 
                END AS [UnitType]
            FROM AssetRequests ar
            INNER JOIN AspNetUsers ua ON ar.Approver = ua.Id
            INNER JOIN AspNetUsers ur ON ar.RequestedBy = ur.Id
            LEFT JOIN Employees e ON ur.Id = e.UserId
            LEFT JOIN Department d ON e.DepartmentId = d.Id
            LEFT JOIN Designations de ON e.DesignationId = de.Id
            INNER JOIN Assets a ON ar.AssetId = a.Id
            WHERE (a.[Name] LIKE '%' + @SearchTerm + '%' OR @SearchTerm IS NULL) -- Apply search filter
            AND (@UserId IS NULL OR @UserId = '' OR ar.RequestedBy = @UserId)
            AND (@Status IS NULL OR ar.Status = @Status)
            ORDER BY ar.Id DESC
                OFFSET ((@PageNumber - 1) * @PageSize) ROWS FETCH NEXT @PageSize ROWS ONLY; ", pageNumberParam, pageSizeParam, searchTermParam, userIdParam, statusParam));

            SqlParameter outputParam = new SqlParameter
            {
                ParameterName = "@Count",
                SqlDbType = SqlDbType.Int,
                Direction = ParameterDirection.Output
            };

            var query = @"
                SELECT @Count = count(1)
                FROM AssetRequests ar
                INNER JOIN AspNetUsers ua ON ar.Approver = ua.Id
                INNER JOIN AspNetUsers ur ON ar.RequestedBy = ur.Id
                INNER JOIN Assets a ON ar.AssetId = a.Id
                WHERE ((a.[Name] LIKE '%' + @SearchTerm + '%' OR @SearchTerm IS NULL))
                AND (@Status IS NULL OR ar.Status = @Status)
                AND (@UserId IS NULL OR @UserId = '' OR ar.RequestedBy = @UserId);";
            await _VertexERPDbContext.Database.ExecuteSqlRawAsync(query, outputParam, searchTermParam, userIdParam, statusParam);

            int count = (int)outputParam.Value;

            return new PagedList<FilterAssetResponseDto>(myRequests.ToList(), count, filter.PageNumber, filter.PageSize);
        }

        public async Task<AssetRequestPagedList<FilterAssetResponseDto>> FilterMyApprovals(BaseFilter filter, string userId, bool isManager, int? status = null)
        {
            try
            {
                status ??= 0;
                var pageNumberParam = new SqlParameter("@PageNumber", SqlDbType.Int) { Value = filter.PageNumber };
                var pageSizeParam = new SqlParameter("@PageSize", SqlDbType.Int) { Value = filter.PageSize };
                var userIdParam = new SqlParameter("@UserId", SqlDbType.NVarChar) { Value = userId };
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
                    FROM AssetRequests ar
                    WHERE ar.Approver = @UserId
                      AND ar.Status = 2 
                      AND ar.ApprovedOn >= DATEADD(HOUR, -24, GETDATE())";

                var approvedCount =  _VertexERPDbContext.Database
                    .SqlQueryRaw<CountResult>(approvedCountQuery, userIdParam)
                    .AsEnumerable().FirstOrDefault();

                var rejectedCountQuery = @"
                    SELECT COUNT(*) AS RejectedCount
                    FROM AssetRequests ar
                    WHERE ar.Approver = @UserId 
                      AND ar.Status = 3 
                      AND ar.ApprovedOn >= DATEADD(HOUR, -24, GETDATE())";
                var rejectedCount = _VertexERPDbContext.Database
                    .SqlQueryRaw<CountResult>(rejectedCountQuery, userIdParam)
                    .AsEnumerable()
                    .FirstOrDefault();  

                var pendingCountQuery = @"
                    SELECT COUNT(*) AS PendingCount
                    FROM AssetRequests ar
                    WHERE ar.Approver = @UserId 
                      AND ar.Status = 0";
                var forwardedCountQuery = @"
                    SELECT COUNT(*) AS PendingCount
                    FROM AssetRequests ar
                    WHERE ar.Approver = @UserId 
                      AND ar.Status = 1";
                var forwardedCount = _VertexERPDbContext.Database
                   .SqlQueryRaw<CountResult>(forwardedCountQuery, userIdParam)
                   .AsEnumerable()
                   .FirstOrDefault()
                   ;
                var pendingCount = _VertexERPDbContext.Database
                    .SqlQueryRaw<CountResult>(pendingCountQuery, userIdParam)
                    .AsEnumerable()
                    .FirstOrDefault()
                    ;

                var totalCountQuery = @"
                        WITH FilteredAssetRequests AS (
                            SELECT 
                                ar.Id
                            FROM AssetRequests ar
                            INNER JOIN Assets a ON ar.AssetId = a.Id
                            INNER JOIN AspNetUsers ua ON ar.Approver = ua.Id
                            INNER JOIN AspNetUsers ur ON ar.RequestedBy = ur.Id
                            LEFT JOIN Employees e ON ur.Id = e.UserId
                            LEFT JOIN Department d ON e.DepartmentId = d.Id
                            WHERE 
                                (@SearchTerm IS NULL OR a.[Name] LIKE '%' + @SearchTerm + '%')
                                AND ar.Approver = @UserId
                                AND (
                                    -- If Status is 0, include both 0 (Pending) and 1 (Forwarded)
                                    (@Status = 0 AND ar.Status IN (0, 1))
                                    OR (@Status IS NULL)  -- If Status is null, show all statuses
                                    OR (@Status IS NOT NULL AND ar.Status = @Status) -- For other specific statuses
                                )
                                AND (
                                    -- If Status is 2 (Approved) or 3 (Rejected), filter results from the last 24 hours
                                    (@Status IN (2, 3) AND ar.ApprovedOn >= DATEADD(HOUR, -24, GETDATE()))
                                    OR (@Status NOT IN (2, 3)) -- For any other statuses, no date filtering is applied
                                )
                        )
                        SELECT COUNT(*) AS TotalCount
                        FROM FilteredAssetRequests;
                        ";

                var totalCountParams = new List<SqlParameter>
                    {
                        new SqlParameter("@SearchTerm", string.IsNullOrEmpty(filter.SearchTerm) ? (object)DBNull.Value : filter.SearchTerm),
                        new SqlParameter("@UserId", userId),
                        new SqlParameter("@Status", status ?? (object)DBNull.Value)
                        
                    };

                var totalCount =  _VertexERPDbContext.Database
                    .SqlQueryRaw<CountResult>(totalCountQuery, totalCountParams.ToArray())
                    .AsEnumerable()
                    .FirstOrDefault();

                ;
                int offset = (filter.PageNumber - 1) * filter.PageSize;
                var sqlQuery = @"
                    WITH FilteredAssetRequests AS (
                        SELECT 
                            ar.Id, 
                            a.Id AS AssetId, 
                            a.[Name] AS AssetName, 
                            ar.RequestedOn, 
                            ar.Quantity, 
                            d.[DepartmentName] AS Department,
                            de.[Type] as Designation,
                            ar.RequestedQuantity,
                            ar.Remarks, 
                            ar.Approver AS ApproverId, 
                            ua.[FullName] AS Approver, 
                            ar.ApprovedOn, 
                            ar.ApprovalRemarks, 
                            ar.[Status] AS StatusId,
                            a.Description,
                            CASE ar.[Status] 
                                WHEN 0 THEN 'Pending' 
                                WHEN 1 THEN 'Forwarded' 
                                WHEN 2 THEN 'Approved'
                                WHEN 3 THEN 'Declined' 
                                WHEN 4 THEN 'Returned'
                                WHEN 5 THEN 'Cancelled'
                                ELSE NULL 
                            END AS [StatusName],
                            ur.[Email] AS RequestedByEmail,
                            ur.FullName AS RequestedByFullName,
                            CASE a.[Type] 
                                WHEN 1 THEN 'Fixed' 
                                WHEN 2 THEN 'Consumable' 
                                WHEN 3 THEN 'Service' 
                            ELSE NULL 
                        END AS [AssetType],
                            CASE a.[UnitType] 
                                WHEN 1 THEN 'Pieces' 
                                WHEN 2 THEN 'Dozen' 
                                WHEN 3 THEN 'Kilograms' 
                                WHEN 4 THEN 'Grams' 
                                WHEN 5 THEN 'Litres' 
                                WHEN 6 THEN 'Packs' 
                                WHEN 7 THEN 'Boxes' 
                                WHEN 8 THEN 'Bottles' 
                                WHEN 9 THEN 'Cartons' 
                                WHEN 10 THEN 'Packets' 
                                WHEN 11 THEN 'Jars' 
                            ELSE NULL 
                        END AS [UnitType]
                        FROM AssetRequests ar
                        INNER JOIN AspNetUsers ua ON ar.Approver = ua.Id
                        INNER JOIN AspNetUsers ur ON ar.RequestedBy = ur.Id
                        LEFT JOIN Employees e ON ur.Id = e.UserId
                        LEFT JOIN Department d ON e.DepartmentId = d.Id
                        LEFT JOIN Designations de ON e.DesignationId = de.Id
                        INNER JOIN Assets a ON ar.AssetId = a.Id
                        WHERE 
                            (@SearchTerm IS NULL OR a.[Name] LIKE '%' + @SearchTerm + '%')
                           AND (
                                -- If Status is 0 or 1, check if the user is a manager or filter by approver
                                ((@Status IN (0, 1)) AND (@IsManager = 1 OR (@IsManager = 0 AND ar.Approver = @UserId)))  
                                -- For other statuses, just check the approver
                                OR (@Status NOT IN (0, 1) AND ar.Approver = @UserId)  
                            )
                            AND (
                                -- If Status is 0, include both 0 (Pending) and 1 (Forwarded)
                                (@Status = 0 AND ar.Status IN (0, 1))
                                OR (@Status IS NULL)  -- If Status is null, show all statuses
                                OR (@Status IS NOT NULL AND ar.Status = @Status) -- For other specific statuses
                            )
                            AND (
                                -- If Status is 2 (Approved) or 3 (Rejected), filter results from the last 24 hours
                                (@Status IN (2, 3) AND ar.ApprovedOn >= DATEADD(HOUR, -24, GETDATE()))
                                OR (@Status NOT IN (2, 3)) -- For any other statuses, no date filtering is applied
                            )
                    )
                    SELECT 
                        * 
                    FROM 
                        FilteredAssetRequests
                    ORDER BY 
                        Id DESC
                    OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;
                    ";


                var parameters = new List<SqlParameter>
                    {
                        new SqlParameter("@SearchTerm", string.IsNullOrEmpty(filter.SearchTerm) ? (object)DBNull.Value : filter.SearchTerm),
                        new SqlParameter("@UserId", userId),
                        new SqlParameter("@Status", status ?? (object)DBNull.Value),
                        new SqlParameter("@Offset", offset),
                        new SqlParameter("@PageSize", filter.PageSize),
                        new SqlParameter("@IsManager", isManager)
                    };

                var myRequests = await _VertexERPDbContext.Database
                    .SqlQueryRaw<FilterAssetResponseDto>(sqlQuery, parameters.ToArray())
                    .ToListAsync();


                return new AssetRequestPagedList<FilterAssetResponseDto>(
                    myRequests.ToList(), totalCount.TotalCount, filter.PageNumber, filter.PageSize, approvedCount.TotalCount, rejectedCount.TotalCount, pendingCount.TotalCount + forwardedCount.TotalCount);
            }
            catch (Exception ex)
            {
                throw ex; 
            }
        }





    }
}
