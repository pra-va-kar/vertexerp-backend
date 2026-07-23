using System.ComponentModel.DataAnnotations;

namespace VertexERP.Domain.Entities
{
    public class AppModule : EntityBase
    {
        [MaxLength(200)]
        public string Name { get; set; }
        public bool IsActive { get; set; }
    }
}
