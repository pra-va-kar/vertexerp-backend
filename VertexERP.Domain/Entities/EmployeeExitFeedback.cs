using System.ComponentModel.DataAnnotations.Schema;

namespace VertexERP.Domain.Entities
{
    public class EmployeeExitFeedback : EntityBase
    {
        [ForeignKey(nameof(Employee))]
        public int EmployeeId { get; set; }
        public virtual Employee Employee { get; set; }
    }
}
