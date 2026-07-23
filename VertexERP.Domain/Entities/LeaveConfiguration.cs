using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VertexERP.Domain.Entities
{
    public class LeaveConfiguration : EntityBase
    {
        [ForeignKey(nameof(FiscalYear))]
        public int FiscalYearId { get; set; }

        [ForeignKey(nameof(LeaveType))]
        public int LeaveTypeId { get; set; }
        public int DaysAllocated { get; set; } 

        public virtual FiscalYear FiscalYear { get; set; }
        public virtual LeaveType LeaveType { get; set; }

    }
}
