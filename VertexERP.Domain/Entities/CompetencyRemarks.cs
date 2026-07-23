using System.ComponentModel.DataAnnotations.Schema;

namespace VertexERP.Domain.Entities
{
    public class CompetencyRemarks: EntityBase
    {
        public required string SelfRemarks {  get; set; }
        public required string SupervisorRemarks { get; set; }
        public int Score { get; set; }
        [ForeignKey(nameof(Reviews))]
        public int ReviewId { get; set; }
        [ForeignKey(nameof(Competency))]
        public int CompetencyId { get; set; }
        public virtual Reviews Reviews { get; set; }    
        public virtual Competency Competency { get; set; }
    }
}
