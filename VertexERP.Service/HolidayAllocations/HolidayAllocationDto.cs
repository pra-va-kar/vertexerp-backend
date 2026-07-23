using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VertexERP.Service.HolidayAllocations
{
    public class HolidayAllocationDto
    {
        public DateOnly Date { get; set; }
        [Required(ErrorMessage = "Title is required")]
        public string? Title { get; set; }
        public string? Remarks { get; set;}
    }
    public class HolidayAllocationUpdateDto
    {
        public DateOnly Date { get; set; }
        public string? Title { get; set; }
        public string? Remarks { get; set; }
    }
    public class HolidayResponse
    {
        public DateOnly Date { get; set; }
        public List<HolidayTitle> Holidays { get; set; }

    }
    public class HolidayTitle
    {
        public string Title { get; set; }
        public string Remarks { get; set; }
    }
}
