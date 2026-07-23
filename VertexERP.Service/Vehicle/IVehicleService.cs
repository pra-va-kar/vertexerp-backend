namespace VertexERP.Service.Vehicle
{
    public interface IVehicleService
    {
        Task<string> AddOrEdit(VehicleDTO vehicleDTO, string loggedInUserId,List<string> errors);
        Task<string> Delete(int Id);
        Task<List<VehicleDTO>> GetAll();
    }
}