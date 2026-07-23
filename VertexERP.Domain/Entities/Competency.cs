using System.ComponentModel.DataAnnotations.Schema;

namespace VertexERP.Domain.Entities
{
    public class Competency:EntityBase
    {
        public required string Name { get; set; }
        [ForeignKey(nameof(Form))]
        public int? FormId { get; set; }
        public virtual Form Form { get; set; }
    }
}
