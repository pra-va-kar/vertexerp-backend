using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VertexERP.Domain.Enum;

namespace VertexERP.Domain.Entities
{
    public class LunchOrder : EntityBase
    {
        public DateOnly Date { get; set; }
        public LunchOrderType LunchOrderType { get; set; }
        public DeliveryStatus DeliveryStatus { get; set; } = DeliveryStatus.Delivered;
        [ForeignKey("Employee")]
        public int EmployeeId { get; set; }
        public virtual Employee Employee { get; set; }
    }
}
