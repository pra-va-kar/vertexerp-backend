namespace VertexERP.Service.LeaveManagement
{
    public interface ILeaveTypeService
    {
        Task<List<LeaveTypeDTO>> GetAll();
    }
}