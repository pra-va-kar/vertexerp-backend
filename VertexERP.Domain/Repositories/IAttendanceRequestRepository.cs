using VertexERP.Domain.Entities;
using VertexERP.Domain.Response;

namespace VertexERP.Domain.Repositories
{
    public interface IAttendanceRequestRepository : IRepositoryBase<AttendanceAdjustmentRequest>
    {
        Task<AssetRequestPagedList<FilterAttendanceRequestResponse>> FilterMyRequests(BaseFilter filter, int employeeId, int? status = null);
        Task<AssetRequestPagedList<FilterAttendanceRequestResponse>> FilterMyApprovals(BaseFilter filter, int employeeId, List<string> roles, int? status = null);
    }
}