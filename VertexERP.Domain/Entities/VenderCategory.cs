
using System.ComponentModel.DataAnnotations.Schema;

namespace VertexERP.Domain.Entities
{
    public class VenderCategory
    {
        public int Id { get; set; }
        [ForeignKey("Vender")]
        public int VenderId { get; set; }
        public virtual Vender Vender { get; set; }
        [ForeignKey("Category")]
        public int CategoryId { get; set; }
        public virtual Category Category { get; set; }
    }
}
