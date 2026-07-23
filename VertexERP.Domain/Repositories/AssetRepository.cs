using VertexERP.Domain.Entities;
using VertexERP.Domain.Response;
using VertexERP.Domain.Repositories;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace VertexERP.Domain.Repositories
{
    public class AssetRepository : RepositoryBase<Asset>, IAssetRepository
    {
        private readonly VertexERPDbContext _VertexERPDbContext;
        private readonly TimeZoneInfo nepalTimeZone;
        public AssetRepository(VertexERPDbContext VertexERPDbContext) : base(VertexERPDbContext)
        {
            nepalTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Nepal Standard Time");
            _VertexERPDbContext = VertexERPDbContext;
        }
        public async Task<PagedList<AssetBalanceResponse>> FilterInventoryBalance(BaseFilter filter)
        {
            var pageNumberParam = new SqlParameter("@PageNumber", SqlDbType.Int) { Value = filter.PageNumber };
            var pageSizeParam = new SqlParameter("@PageSize", SqlDbType.Int) { Value = filter.PageSize };
            var searchTermParam = new SqlParameter("@SearchTerm", SqlDbType.NVarChar) { Value = string.IsNullOrWhiteSpace(filter.SearchTerm) ? DBNull.Value : filter.SearchTerm };

            var assets = await Task.FromResult(_VertexERPDbContext.Database
               .SqlQueryRaw<AssetBalanceResponse>(@"
                  SELECT 
                    a.Id,
                    a.Name,
                    a.Quantity,
                    a.Quantity - ISNULL(SUM(ar.Quantity), 0) AS Balance
                    FROM 
                        Assets a
                    LEFT JOIN 
                        AssetRequests ar ON a.Id = ar.AssetId AND ar.[Status] = 2 AND ar.IsDeleted = 0
                    WHERE 
                        a.IsDeleted = 0 
                        AND (a.[Name] LIKE '%' + @SearchTerm + '%' OR @SearchTerm IS NULL) -- Apply search filter
                    GROUP BY 
                        a.Id, a.Name, a.Quantity
                    ORDER BY
                        a.Id DESC
                    OFFSET
                        (@PageNumber - 1) * @PageSize ROWS 
                    FETCH NEXT 
                        @PageSize ROWS ONLY;", pageNumberParam, pageSizeParam, searchTermParam));

            SqlParameter outputParam = new SqlParameter
            {
                ParameterName = "@Count",
                SqlDbType = SqlDbType.Int,
                Direction = ParameterDirection.Output
            };

            var query = @"
                SELECT @Count = count(1)
                FROM Assets a
                WHERE (a.[Name] LIKE '%' + @SearchTerm + '%' OR @SearchTerm IS NULL)
                AND a.IsDeleted = 0;";
            await _VertexERPDbContext.Database.ExecuteSqlRawAsync(query, outputParam, searchTermParam);

            int count = (int)outputParam.Value;

            return new PagedList<AssetBalanceResponse>(assets.ToList(), count, filter.PageNumber, filter.PageSize);
        }

        public async Task<List<Asset>> GetByIdsAsync(List<int> ids)
        {
            return await _VertexERPDbContext.Assets.Where(x => ids.Contains(x.Id)).ToListAsync();
        }
    }
}
