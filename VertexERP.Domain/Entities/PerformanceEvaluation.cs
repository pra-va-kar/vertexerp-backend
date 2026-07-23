using System.ComponentModel.DataAnnotations.Schema;

namespace VertexERP.Domain.Entities
{
    public class PerformanceEvaluation :EntityBase
    {
        public decimal SelfScore { get; set; }
        public decimal SupervisorScore { get; set; }
        [ForeignKey(nameof(Criteria))]
        public int CriteriaId { get; set; }
        [ForeignKey(nameof(Reviews))]
        public int ReviewId { get; set; }
        
        public virtual Reviews Reviews { get; set; }
        public virtual Criteria Criteria { get; set; }

    }
}
