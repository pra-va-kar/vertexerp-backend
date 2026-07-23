using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VertexERP.Domain.Enum;

namespace VertexERP.Domain.Entities
{
    public class EmployeeLeaveLog : EntityBase
    {
        [ForeignKey("Leave")]
        public int LeaveId { get; set; }    
        [ForeignKey("ActionBy")]
        public int ActionById { get; set; }
        public LeaveStatus LeaveStatus { get; set; }
        public string Remarks { get; set; }
        public virtual EmployeeLeave Leave { get; set; }
        public virtual Employee ActionBy { get; set; }
    }
}
