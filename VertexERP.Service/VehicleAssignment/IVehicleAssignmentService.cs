namespace VertexERP.Service.VehicleAssignment
{
    public interface IVehicleAssignmentService
    {
        Task<VehicleAssignmentResponse> AddOrEdit(VehicleAssignmentDTO dto, string loggedInUserId);
        Task<string> Delete(int EmployeeId);
        Task<List<VehicleAssignmentResponse>> GetAll(int? vehicleId);
        Task<List<EmployeeWithUnassignedVeicleDTO>> GetEmployeeWithVehicleUnassigned();
    }
}