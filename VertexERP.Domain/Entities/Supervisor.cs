using System.ComponentModel.DataAnnotations.Schema;

namespace VertexERP.Domain.Entities
{
    public class Supervisor : EntityBase
    {
        [ForeignKey("Employee")]    
        public int EmployeeId { get; set; }
        [ForeignKey("SupervisorEmployee")]
        public int SupervisorId { get; set; }
        public virtual Employee Employee { get; set; }  
        public virtual Employee SupervisorEmployee { get; set; }
        public bool IsActive { get; set; } = true;  
    }
}
