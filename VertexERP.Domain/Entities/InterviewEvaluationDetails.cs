using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using VertexERP.Domain.Enum;

namespace VertexERP.Domain.Entities
{
    public class InterviewEvaluationDetails : EntityBase
    {
        [ForeignKey(nameof(InterviewEvaluation))]
        public int InterviewEvalutaionId { get; set; }
        public InterviewScoreCriteria Criteria { get; set; }
        public decimal Score { get; set; }
        [StringLength(500)]
        public string? Remarks { get; set; }
        public virtual InterviewEvaluation InterviewEvaluation { get; set; }
    }
}
