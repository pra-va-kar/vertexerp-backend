using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VertexERP.Domain.Enum;

namespace VertexERP.Domain.Entities
{
    public class Attendance : EntityBase
    {
        public DateTimeOffset? PunchInTime { get; set; } = DateTimeOffset.Now;
        public string? PunchInRemarks { get; set; }
        public DateTimeOffset? PunchOutTime { get; set; }
        public string? PunchOutRemarks { get; set; }
        [ForeignKey("Employee")]
        public int EmployeeId { get; set; }
        public virtual Employee Employee { get; set; }
    }
}
