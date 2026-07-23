using VertexERP.Service.EmployeeLeaveRequest;

namespace VertexERP.Service.Dashboard
{
    public interface IDashboardService
    {
        Task<List<DepartmentWiseEmployee>> GetDepartmentWiseEmployees();
        Task<Dictionary<string, object>> GetEmployeeCount();
        Task<List<DinnerDTO>> GetDinnerCount();
        Task<LeaveDTO> GetLeaveCount();
        Task<List<EmployeeTypeDTO>> GetEmployeeTypeCount();
        Task<DateDTO> GetDateTime();
        Task<AttendanceDTO> GetAttendanceCount();
        Task<List<LeaveRequestDashboardDto>> GetManagerLeaveRequests();
        Task<List<LeaveRequestDashboardDto>> GetHrLeaveRequests();
        Task<List<AssetRequestDashboardDto>> GetHRAssetRequestDashboardDto(string approverId);
        Task<List<AssetRequestDashboardDto>> GetManagerAssetRequestDashboardDto(string approverId);

        Task<List<PunchInPunchOutDTO>> GetPunchInPunchOutDetails();
        Task<PunchInPunchOutTimeDTO> GetPunchInPunchOutTime(string loggedInUserId);
        Task<List<DesignationWiseEmployee>> GetDesignationWiseEmployees();

    }
}