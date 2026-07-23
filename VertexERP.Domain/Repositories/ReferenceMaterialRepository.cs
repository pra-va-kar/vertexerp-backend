using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using VertexERP.Common.Response;
using VertexERP.Domain.Entities;
using VertexERP.Domain.Response;

namespace VertexERP.Domain.Repositories
{
    public class ReferenceMaterialRepository : RepositoryBase<ReferenceMaterial>,IReferenceMaterialRepository
    {
        private readonly VertexERPDbContext _context;

        public ReferenceMaterialRepository(VertexERPDbContext context) : base(context)
        {
            _context = context;    
        }

        public async Task<ReferenceMaterialDetailedResponseDto> GetReferenceMaterials(string filterQuery = null, int pageSize = 10, int pageCount = 1)
        {
           int offset = (pageCount - 1) * pageSize;
           var sqlQuery = @"
            SELECT 
                rm.[DepartmentId] as DepartmentId,
                rm.[Link],
                d.[DepartmentName]
            FROM
                [ReferenceMaterials] rm
            INNER JOIN
                [Department] d ON rm.[DepartmentId] = d.[Id]
            WHERE
                (@filterQuery IS NULL OR 
                (LOWER(d.[DepartmentName]) LIKE LOWER(@filterQuery) OR 
                LOWER(rm.[Link]) LIKE LOWER(@filterQuery)))
            ORDER BY
                rm.[Id]
            OFFSET @offset ROWS FETCH NEXT @pageSize ROWS ONLY;
            ";
           var likeQuery = string.IsNullOrWhiteSpace(filterQuery)
                ? (object)DBNull.Value
                : $"%{filterQuery.ToLower()}%";

           var parameters = new[]
                {
                new SqlParameter("@filterQuery",likeQuery),
                new SqlParameter("@offset", offset),
                new SqlParameter("@pageSize", pageSize)
                };
           var materials = _context.Database
                    .SqlQueryRaw<ReferenceMaterialResponseDto>(sqlQuery, parameters.ToArray())
                    .AsEnumerable()
                    .ToList();
            var countQuery = @"
            SELECT COUNT(*) AS TotalCount
            FROM 
                [ReferenceMaterials] rm 
            LEFT JOIN
                [Department] d ON rm.[DepartmentId] = d.[Id]
            WHERE
                (@filterQuery IS NULL OR 
                (LOWER(d.[DepartmentName]) LIKE LOWER(@filterQuery) OR 
                LOWER(rm.[Link]) LIKE LOWER(@filterQuery)));
            ";
            var countParameters = new List<SqlParameter>
                {
                    new SqlParameter("@filterQuery",likeQuery)
                };
            var totalCount = _context.Database
                  .SqlQueryRaw<CountResult>(countQuery, countParameters.ToArray())
                  .AsEnumerable()
                  .FirstOrDefault();
            return new ReferenceMaterialDetailedResponseDto
            {
               Materials = materials,
               TotalCount = totalCount?.TotalCount ?? 0
            };
        }

        public async Task<ReferenceMaterialTrackingDetailedResponseDto> GetReferenceMaterialTracking(string filterQuery = null, int pageSize = 10, int pageCount = 1)
        {
            try { 
            int offset = (pageCount - 1) * pageSize;
            var sqlQuery = @"
            SELECT 
               u.[FullName],
               u.[Id] as UserId,
               e.[Id] as EmployeeId,
               rm.[DepartmentId] as DepartmentId,
               rm.[Link],
               d.[DepartmentName],
               rmt.[CompletionStatus],
               rmt.[CreatedOn],
               CASE 
                   WHEN rmt.[CompletionStatus] = 0 THEN 'Not Started'
                   WHEN rmt.[CompletionStatus] = 1 THEN 'In Progress'
                   WHEN rmt.[CompletionStatus] = 2 THEN 'Completed'
                   ELSE 'Unknown'
               END AS CompletionStatusName
            FROM
                AspNetUsers u
            INNER JOIN
                Employees e ON u.[Id] = e.[UserId]
            INNER JOIN
                Department d ON e.[DepartmentId] = d.[Id]
            INNER JOIN
                ReferenceMaterials rm ON e.[DepartmentId] = rm.[DepartmentId]
            INNER JOIN
                ReferenceMaterialCompletionTrackings rmt ON rm.[Id] = rmt.[ReferenceMaterialId]
            WHERE
                (@filterQuery IS NULL OR 
                (LOWER(d.[DepartmentName]) LIKE LOWER(@filterQuery) OR 
                LOWER(rm.[Link]) LIKE LOWER(@filterQuery) OR
                LOWER(u.[FullName]) LIKE LOWER(@filterQuery)))
            ORDER BY
                rmt.[Id]
            OFFSET @offset ROWS FETCH NEXT @pageSize ROWS ONLY;";
            var likeQuery = string.IsNullOrWhiteSpace(filterQuery)
               ? (object)DBNull.Value
               : $"%{filterQuery.ToLower()}%";

            var parameters = new[]
                {
                new SqlParameter("@filterQuery",likeQuery),
                new SqlParameter("@offset", offset),
                new SqlParameter("@pageSize", pageSize)
                };
            var materialTracking = _context.Database
                    .SqlQueryRaw<ReferenceMaterialTrackingResponseDto>(sqlQuery, parameters.ToArray())
                    .AsEnumerable()
                    .ToList();
            var countQuery = @"
            SELECT COUNT(*) AS TotalCount
            FROM 
                AspNetUsers u
            INNER JOIN
                Employees e ON u.[Id] = e.[UserId]
            INNER JOIN 
                Department d ON e.[DepartmentId] = d.[Id]
            INNER JOIN
                ReferenceMaterials rm ON e.[DepartmentId] = rm.[DepartmentId]   
            INNER JOIN
                ReferenceMaterialCompletionTrackings rmt ON rm.[Id] = rmt.[ReferenceMaterialId]
            WHERE
                (@filterQuery IS NULL OR 
                (LOWER(d.[DepartmentName]) LIKE LOWER(@filterQuery) OR 
                LOWER(rm.[Link]) LIKE LOWER(@filterQuery) OR
                LOWER(u.[FullName]) LIKE LOWER(@filterQuery)));
            ";
            var countParameters = new List<SqlParameter>
                {
                    new SqlParameter("@filterQuery",likeQuery)
                };
            var totalCount = _context.Database
                  .SqlQueryRaw<CountResult>(countQuery, countParameters.ToArray())
                  .AsEnumerable()
                  .FirstOrDefault();
            return new ReferenceMaterialTrackingDetailedResponseDto() { TotalCount = totalCount?.TotalCount ?? 0, TrackingMaterials = materialTracking };
                }
            catch(Exception e)
            {
                Console.WriteLine(e);
                throw new Exception();
            }

        }
    }
}
