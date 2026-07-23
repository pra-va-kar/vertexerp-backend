using System.ComponentModel.DataAnnotations.Schema;

namespace VertexERP.Domain.Entities
{
    public class ReviewQuestions : EntityBase
    {
        public  required string Questions {get;set;}
        public bool ForSupervisor {get;set;}
        [ForeignKey(nameof(Competency))]
        public required int CompetencyId { get; set; }
        public required int Order { get; set; }
        public bool IsRequired { get; set; }
        public virtual Competency Competency { get; set; }
    }
}
