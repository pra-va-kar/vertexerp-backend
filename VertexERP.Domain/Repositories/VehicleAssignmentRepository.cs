using VertexERP.Domain.Entities;

namespace VertexERP.Domain.Repositories
{
    public class VehicleAssignmentRepository : RepositoryBase<VehicleAssignment>, IVehicleAssignmentRepository
    {
        public VehicleAssignmentRepository(VertexERPDbContext context) : base(context)
        {

        }
    }
}
