using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VertexERP.Domain.Entities;
using VertexERP.Domain.Response;

namespace VertexERP.Domain.Repositories
{
    public class AssetReturnRepository : RepositoryBase<AssetReturn>, IAssetReturnRepository
    {
        private readonly VertexERPDbContext _context;
        public AssetReturnRepository(VertexERPDbContext context) : base(context)
        {
            this._context = context;
        }

        public async Task<PagedList<AssetReturnResponse>> GetPendingAssetReturnRequests(string? userId, int? pageNumber = 1, int? pageSize = 10)
        {
            try
            {
                var offset = (pageNumber - 1) * pageSize;

                var parameters = new List<SqlParameter>
                {
                    new SqlParameter("@PageNumber", SqlDbType.Int) { Value = pageNumber ?? 1 },
                    new SqlParameter("@PageSize", SqlDbType.Int) { Value = pageSize },
                    new SqlParameter("@Offset", SqlDbType.Int) { Value = offset },
                    new SqlParameter("@UserId", SqlDbType.NVarChar) { Value = userId ?? (object)DBNull.Value }
                };

                var myRequestsQuery = @"
                SELECT
                    ar.Id,
                    arq.Id as AssetRequestId,
                    arq.Quantity,
                    ar.Quantity as RequestedQuantity,
                    ua.[FullName] as RequestedBy,
                    a.Name as AssetName,
                    arq.Remarks,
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
                    END as UnitType,
                    CASE a.[Type] 
                        WHEN 1 THEN 'Fixed' 
                        WHEN 2 THEN 'Consumable' 
                        WHEN 3 THEN 'Service' 
                        ELSE NULL 
                    END AS [AssetType],
                    ar.CreatedOn
                FROM AssetReturns ar
                INNER JOIN AssetRequests arq ON ar.AssetRequestId = arq.Id
                INNER JOIN Assets a ON arq.AssetId = a.Id
                INNER JOIN AspNetUsers ua ON arq.RequestedBy = ua.Id
                WHERE ar.Status = 0
                  AND (@UserId IS NULL OR ua.Id = @UserId)
                ORDER BY ar.Id DESC
                OFFSET @Offset ROWS
                FETCH NEXT @PageSize ROWS ONLY;
                ";

                var countQuery = @"
            SELECT COUNT(*) AS TotalCount
            FROM AssetReturns ar
            INNER JOIN AssetRequests arq ON ar.AssetRequestId = arq.Id
            INNER JOIN AspNetUsers ua ON arq.RequestedBy = ua.Id
            WHERE ar.Status = 0
              AND (@UserId IS NULL OR ua.Id = @UserId)
            ";

                var assetReturnList = await _context.Database
                    .SqlQueryRaw<AssetReturnResponse>(myRequestsQuery, parameters.ToArray())
                    .ToListAsync();

                var totalCount = await _context.Database
                    .SqlQueryRaw<CountResult>(countQuery, parameters.ToArray())
                    .FirstOrDefaultAsync();

                return new PagedList<AssetReturnResponse>(
                    assetReturnList,
                    totalCount.TotalCount,
                    pageNumber!.Value,
                    pageSize!.Value
                );
            }
            catch (Exception ex)
            {
                Console.Write(ex);
                throw new Exception();
            }
        }



    }
}
