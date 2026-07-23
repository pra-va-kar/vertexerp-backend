using System.ComponentModel.DataAnnotations;
using VertexERP.Domain.Enum;

namespace VertexERP.Domain.Entities
{
    public class Form : EntityBase
    {
        [StringLength(200)]
        public required string Name { get; set; }
        public FormStatus Status { get; set; }
    }
}
