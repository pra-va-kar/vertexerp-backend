using VertexERP.Domain.Entities;
using VertexERP.Domain.Response;

namespace VertexERP.Service.PhysicalVerfication
{
    public interface IPhysicalVerificationService
    {
        Task<AssetPhysicalVerification> Verify(PhysicalVerificationRequestDto dto);
        Task<PagedList<PhysicalVerificationResponse>> FilterVerifications(BaseFilter filter, int assetRequestId);
    }
}
