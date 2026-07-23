using System.ComponentModel.DataAnnotations;

namespace VertexERP.Domain.Entities
{
    public class Experience : EntityBase
    {
        [MaxLength(300)]
        public string Name { get; set; }
    }
}
