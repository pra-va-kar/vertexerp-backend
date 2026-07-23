using System.ComponentModel.DataAnnotations;

namespace VertexERP.Domain.Entities
{
    public class OfficeEvent : EntityBase
    {
        [Required(ErrorMessage = "Date is required")]
        public DateOnly Date { get; set; }
        [MaxLength(100)]
        public string? Title { get; set; }
        [MaxLength(200)]
        public string? Remarks { get; set; }
    }
}
