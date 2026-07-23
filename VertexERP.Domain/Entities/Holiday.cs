using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VertexERP.Domain.Entities
{
    public class HolidayAllocation : EntityBase
    {
        [Required(ErrorMessage = "Date is required")]
        public DateOnly Date { get; set; }
        public string? Title { get; set; }
        public string? Remarks { get; set; }

    }
}
