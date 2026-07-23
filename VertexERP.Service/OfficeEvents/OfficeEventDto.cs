using System.ComponentModel.DataAnnotations;

namespace VertexERP.Service.OfficeEvents
{
    public class OfficeEventDto
    {
        [Required(ErrorMessage = "Date is required")]
        public DateOnly Date { get; set; }
        [MaxLength(100)]
        public string? Title { get; set; }
        [MaxLength(200)]
        public string? Remarks { get; set; }
    }

    public class OfficeEventResponse
    {
        public DateOnly Date { get; set; }
        public List<OfficeEventTitle> OfficeEvents { get; set; }
    }

    public class OfficeEventTitle
    {
        public string Title { get; set; }
        public string Remarks { get; set; }
    }
}
