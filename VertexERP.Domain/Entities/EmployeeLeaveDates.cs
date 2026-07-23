using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VertexERP.Domain.Entities
{
    public class EmployeeLeaveDates : EntityBase
    {
        [ForeignKey("EmployeeLeave")]
        public int EmployeeLeaveId { get; set; }
        public DateOnly Date { get; set; }
        public virtual EmployeeLeave EmployeeLeave { get; set; }
    }
}
