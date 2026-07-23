using VertexERP.Domain.Entities;

namespace VertexERP.Domain.Repositories
{
    public class VehicleRespository: RepositoryBase<Vehicle>, IVehicleRepository
    {
        public VehicleRespository(VertexERPDbContext context) : base(context)
        {

        }
    }
}
