using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VertexERP.Domain.Enum;

namespace VertexERP.Domain.Entities
{
    public class EmployeeLeave : EntityBase
    {
        [ForeignKey("Employee")]
        public int EmployeeId { get; set; }
        public string LeaveReason { get; set; }
        [MaxLength(200)]
        public string Subject { get; set; }
        [ForeignKey("LeaveType")]
        public int LeaveTypeId { get; set; }
        public LeaveStatus Status { get; set; } = LeaveStatus.Pending;

        public decimal TotalDays { get; set; }
        public HalfDayType? HalfDayShift { get; set; }
        [ForeignKey("Approver")]
        public int? ApproverId { get; set; }
        public string? AttachmentUrl { get; set; }
        public virtual Employee Employee { get; set; }
        public virtual LeaveType LeaveType { get; set; }
        public virtual Employee Approver { get; set; }
        public virtual ICollection<EmployeeLeaveLog> EmployeeLeaveLogs { get; set; }
        public virtual ICollection<EmployeeLeaveDates> EmployeeLeaveDates { get; set; }
    }
    
}
