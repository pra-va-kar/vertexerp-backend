using System.ComponentModel.DataAnnotations.Schema;

namespace VertexERP.Domain.Entities
{
    public class Criteria:EntityBase
    {
        public required string Name { get; set; }
        public string Description { get; set; }
        public required int EndingScore { get; set; }
        public required decimal Interval { get; set; }
        [ForeignKey(nameof(Competency))]
        public int CompetencyId { get; set; }
        public required int Order { get; set; }
        public required int StartingScore { get; set; }
        public bool ForSupervisor { get; set; }
        public bool IsRequired { get; set; }
        public virtual Competency Competency { get; set; }
    }
}
