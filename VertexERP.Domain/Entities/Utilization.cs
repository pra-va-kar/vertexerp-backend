using System.ComponentModel.DataAnnotations.Schema;

namespace VertexERP.Domain.Entities
{
    public class Utilization : EntityBase
    {
        [ForeignKey("Project")]
        public int ProjectId { get; set; }

        [ForeignKey("Employee")]
        public int EmployeeId { get; set; }

        public double PercentageAllocated { get; set; }

        public DateTimeOffset AssignedOn { get; set; } = DateTimeOffset.Now;

        public DateTimeOffset? ReleasedOn { get; set; }

        public virtual Employee Employee { get; set; }

        public virtual Project Project { get; set; }
    }
}
