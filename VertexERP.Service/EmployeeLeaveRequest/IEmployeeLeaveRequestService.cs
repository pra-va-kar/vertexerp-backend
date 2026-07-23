using VertexERP.Domain.Enum;
using VertexERP.Domain.Response;

namespace VertexERP.Service.EmployeeLeaveRequest
{
    public interface IEmployeeLeaveRequestService
    {
        Task RequestLeave(EmployeeLeaveRequestDto employeeLeaveRequestDto, List<string> errors);
        Task UpdateLeaveRequest(int leaveRequestId, string forwardedById, LeaveStatus targetStatus, string? remarks, List<string> errors, string redirectingUrl);
        Task<EmployeeLeaveResponseDto?> EmployeeLeaveRequestDto(int leaveRequestId);
        Task<EmployeeLeaveResponseDetailDto> GetEmployeeLeavesAsync(
         string filterQuery = null,
         LeaveStatus? leaveStatus = null,
         DateTime? specificDate = null,
         int pageSize = 10,
         int pageCount = 1);
        Task<LeaveResponseEmployeeId> GetLeaveByEmployeeId(int Id, List<string> errors);
        Task<PagedList<EmployeeRequestHistoryDto>> GetEmployeeLeaveRequestHistoryAsync(List<string> errors,string userId, int pageSize = 10, int pageCount = 1);
        Task<string> CancelRequest(CancelLeaveRequestDTO dto, string loggedInUserId);
        Task EditRequest(EditLeaveRequestDTO dto, string loggedInUserId, List<string> errors);
        Task<List<LeaveSheetResponse>> GetLeaveSheet(DateOnly? FromDate, DateOnly? ToDate, string? SearchTerm, string loggedInUserId);
    }
}
