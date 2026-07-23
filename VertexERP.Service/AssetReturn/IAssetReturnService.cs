using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VertexERP.Domain.Response;

namespace VertexERP.Service.AssetReturn
{
    public interface IAssetReturnService
    {
        Task RequestAssetReturn(AssetReturnRequestDto dto, List<string> errors);
        Task<List<AssetReturnDetailResponseDto>> RequestAssetReturnDetail(int assetRequestId,List<string> errors);
        Task ApproveAssetReturn(AssetReturnApproveDto dto, List<string> errors);
        Task<PagedList<AssetReturnResponse>> GetPendingAssetReturnRequests(string? userId,int? pageNumber = 1, int? pageSize = 10);
    }
}
