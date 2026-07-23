using System.ComponentModel.DataAnnotations.Schema;

namespace VertexERP.Domain.Entities
{
    public class VehicleAssignment : EntityBase
    {
        [ForeignKey("Employee")]
        public int EmployeeId { get; set; }
        [ForeignKey("Vehicle")]
        public int VehicleId { get; set; }
        public virtual Employee Employee { get; set; }
        public virtual Vehicle Vehicle { get; set; }
    }
}
