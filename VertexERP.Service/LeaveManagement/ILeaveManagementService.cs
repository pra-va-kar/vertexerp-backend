using VertexERP.Common.Response;

namespace VertexERP.Service.LeaveManagement
{
    public interface ILeaveManagementService
    {
        Task<List<LeaveResponse>> GetAll();
        Task<LeaveResponse> GetById(int fiscalYearId);
        Task<string> CreateOrEdit(CreateLeaveAllocationDTO request, string loggedInUser, List<string> errors);

    }
}