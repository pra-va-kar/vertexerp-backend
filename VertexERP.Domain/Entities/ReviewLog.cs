using System.ComponentModel.DataAnnotations.Schema;
using VertexERP.Domain.Enum;

namespace VertexERP.Domain.Entities
{
    public class ReviewLog : EntityBase
    {
        [ForeignKey(nameof(Review))]
        public int ReviewId { get; set; }
        public ReviewStatus ReviewStatus { get; set; }
        public FormSaveStatus FormSaveStatus { get; set; }
        public virtual Reviews Review { get; set; }
    }
}
