using VertexERP.Domain.Response;

namespace VertexERP.Service.AttendanceRequest
{
    public interface IAttendanceRequestService
    {
        Task<string> RequestAttendanceAdjustment(AttendanceRequestDTO requestDTO, string loggedInUserId);
        Task<AttendanceRequestResponse> GetAttendanceRequestDetails(int requestId);
        Task<AssetRequestPagedList<FilterAttendanceRequestResponse>> FilterMyRequest(BaseFilter filter, int? Status = null);
        Task<AssetRequestPagedList<FilterAttendanceRequestResponse>> FilterMyApprovals(BaseFilter filter, int? Status = null);
        Task<string> AttendanceRequestApproval(AttendanceRequestApprovalDTO approvalDTO, string loggedInUserId);
        Task<string> CancelAttendanceRequest(int requestId, string loggedInUserId);
    };
}