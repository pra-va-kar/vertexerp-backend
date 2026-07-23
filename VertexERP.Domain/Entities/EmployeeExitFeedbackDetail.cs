using System.ComponentModel.DataAnnotations.Schema;

namespace VertexERP.Domain.Entities
{
    public class EmployeeExitFeedbackDetail : EntityBase
    {
        [ForeignKey(nameof(EmployeeExitFeedback))]
        public int EmployeeExitFeedbackId { get; set; }
        public required string Question { get; set; }
        public required string Answer { get; set; }
        public virtual EmployeeExitFeedback EmployeeExitFeedback { get; set; }
    }
}
