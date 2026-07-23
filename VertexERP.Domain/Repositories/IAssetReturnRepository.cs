using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VertexERP.Domain.Entities;
using VertexERP.Domain.Migrations;
using VertexERP.Domain.Response;

namespace VertexERP.Domain.Repositories
{
    public interface IAssetReturnRepository : IRepositoryBase<AssetReturn>
    {
        Task<PagedList<AssetReturnResponse>> GetPendingAssetReturnRequests(string? userId, int? pageNumber = 1, int? pageSize = 10);

    }
}
