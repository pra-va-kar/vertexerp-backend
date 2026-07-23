using System.ComponentModel.DataAnnotations.Schema;
using VertexERP.Domain.Enum;

namespace VertexERP.Domain.Entities
{
    public class ReferenceMaterialCompletionTracking : EntityBase
    {
        [ForeignKey("Employee")]
        public int EmployeeId { get; set; }

        [ForeignKey("ReferenceMaterial")]
        public int ReferenceMaterialId { get; set; }
        public ReferenceMaterialCompletionStatus CompletionStatus { get; set; }
        public virtual Employee Employee { get; set; }
        public virtual ReferenceMaterial ReferenceMaterial { get; set; }
    }
}
